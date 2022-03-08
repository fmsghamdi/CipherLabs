using CL.ActiveEngine.AD.Jobs.Queues;
using CL.ActiveEngine.Core.Connectors;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Data.Automation;
using CL.ActiveEngine.Core.DBUtility;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Synchronize;
using CL.ActiveEngine.Workflow.ADSync;
using CL.ActiveEngine.Workflow.ADSync.Services;
using CL.ActiveEngine.Workflow.ADSync.Services.OfficeApp;
using CL.ActiveEngine.Workflow.ADSync.Utility;
using CL.Entity.SyncAD;
using Microsoft.EntityFrameworkCore;
using Microsoft.Graph;
using Synk.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace Synk.Identity.Management.Automation
{
    public class UserProvisioning
    {

        private readonly ActiveContext _context;
        private readonly ITaskService _taskService;
        private readonly IBackgroundTaskQueue _taskQueue;
        private readonly IServiceProvider _service;
        private readonly IApiReaderService _apiReader;
        private GraphServiceClient _graphClient;
        private DbCommand command;
        string[] _scopes = new string[] { "Directory.ReadWrite.All", "User.ReadWrite.All" };
        public UserProvisioning(ActiveContext context, ITaskService taskService,
            IBackgroundTaskQueue taskQueue,
            IServiceProvider services,
            IApiReaderService apiReader)
        {
            _context = context;
            _taskService = taskService;
            _taskQueue = taskQueue;
            _service = services;
            _apiReader = apiReader;
        }
        public async Task StartProcessingAsync()
        {

            //Load Driver Only one right now
            //Define Password generator
            var generator = PasswordFactory.CreatePasswordGenerator();
            //Check the driver status
            var driverList = await _context
                .SyncDrivers.Include(s => s.SyncDataSource)
                .Where(s => s.SyncStatus == SyncStatus.Running)
                .AsNoTracking()
                .ToListAsync();

            if (driverList.Count == 0)
                driverList = await _context.SyncDrivers
                .Include(s => s.SyncDataSource)
                .Where(s => s.SyncStatus == SyncStatus.Configured
                || s.SyncStatus == SyncStatus.Completed).AsNoTracking().ToListAsync();
            foreach (var driver in driverList)
            {
                //Check data source first
                var datasource = driver.SyncDataSource;
                var connection = await DbFactory.CreateConnectionAsync(driver.SyncDataSource.DbType,
                    driver.MapConnection());

                //Check first if there is instant exist sync
                var (transaction, totalRows) = await InitExistSync(driver, connection);
                if (transaction != null)
                {
                    if (transaction.SyncInstant.HasValue) // Mean there is a sync run instanlty
                    {
                        if (!transaction.SyncInstant.Value)
                            if (DateTime.Now < driver.RunAt) //Means sync timde did not come yet
                                continue;
                    }
                }
                else
                {
                    //(transaction, totalRows) = await InitNewSync(driver, connection);

                    //Check  to add new transaction based on datetime
                    if (DateTime.Now >= driver.RunAt) //Start sync
                    {
                        (transaction, totalRows) = await InitNewSync(driver, connection);
                    }
                    else
                        continue;
                }


                //Its must runing
                await UpdateDriverStatusAsync(driver);

                //Load the connection columns
                var syncColumns = _context.ColumnAttributeMappings.Where(c => c.SyncDriverID == driver.SyncDriverID).ToList();

                // Get Colummns list dynamic
                var noDuplicateColumns = syncColumns.GroupBy(c => c.ColumnName)
                      .Select(c => c.First())
                      .Where(c => c.DynamicType == true)
                      .Select(c => c.ColumnName).ToList();
                string columnList = string.Join(",", noDuplicateColumns);
                ////Get Columns list fixed
                //var fixedColumns = syncColumns.Where(c => c.DynamicType == false).ToList();



                //Declare Db columns and AD attribute
                Dictionary<string, BasicData> mapperList = new Dictionary<string, BasicData>();
                //Declare Variables
                int lastPageSyncIndex = transaction.CurrentPage, pages = 0, pageSize;

                pageSize = 1000;
                pages = Calculator.TotalPages(pageSize, totalRows);

                //Declare item Map
                ItemMap itemMap = new ItemMap(_context);
                var updateRequired = totalRows > 0;
                while(updateRequired)
                //for (int currentPage = lastPageSyncIndex; currentPage <= pages; currentPage++)
                {
                    //Clear mapper list for each sync driver
                    mapperList.Clear();

                    //if (datasource.DbType == DbType.API)
                    //{
                    //    if (transaction.SyncMode == SyncMode.Full)
                    //    {
                    //        var result = await _apiReader.FullSync(datasource.BaseAddress, driver.TableName, currentPage * pageSize, pageSize);
                    //        result.MapColumns(syncColumns, driver, mapperList, generator);
                    //    }
                    //    else
                    //    {
                    //        var result = await _apiReader.PartialSync(datasource.BaseAddress, driver.TableName, driver.LastRun.Value, currentPage * pageSize, pageSize);
                    //        result.MapColumns(syncColumns, driver, mapperList, generator);
                    //    }
                    //}
                    //else
                    //{
                    //    PaginationSettingBuilder builder = new PaginationSettingBuilder();
                    //    var paginationSettings = builder.SetColumnList(columnList)
                    //        .SetDriver(driver)
                    //        .SetPageSize(pageSize)
                    //        .SetTransactionPage(currentPage)
                    //        .SetTransactionType(transaction.SyncMode)
                    //        .Build();

                    //    var paginationData = PaginationFactory.CreateDataPagination(driver.SyncDataSource.DbType, connection.CreateCommand());
                    //    var commandDb = paginationData.CreateDataPage(paginationSettings);


                    //    await itemMap.StartItemMapAsync(driver, transaction.SyncTransactionID, syncColumns, mapperList, commandDb, generator);

                    //    //Release the resourses;         
                    //    paginationData.Dispose();
                    //    commandDb.Dispose();
                    //}
                    //Remove duplication
                    var columngroups = syncColumns.Select(c => c.ColumnName).ToArray();
                    var columnsList = columngroups.ToList();
                    columnsList.Add(driver.PKName);
                    //columnsList.Add(driver.PasswordSuffix);
                    var columnsArray = columnsList.GroupBy(s => s).Select(s => s.First()).ToArray();
                    var columnsString = string.Join(",", columnsArray.Where(s => s != null));


                    string commandText = $"select top 1000 {columnsString},UpdateRequired from {driver.TableName}  where updaterequired=1";
                    //order by {driver.PKName} offset {currentPage}*{pageSize} rows fetch next {pageSize} rows only";

                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = new SqlCommand(commandText, connection as SqlConnection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    var dataTable = itemMap.StartItemMapAsync(driver, transaction.SyncTransactionID, syncColumns, mapperList, generator, table);

                    //Create instance
                    if (mapperList.Count > 0)
                    {


                        if (driver.DomainSourceType == DomainSourceOption.ActiveDirectory)
                        {
                            var userBbuilder = new UserBuilder();
                            //Load domain
                            var domain = await _context.DomainSettings.Where(d => d.DomainSettingID == driver.DomainSourceID)
                                .FirstOrDefaultAsync();
                            await userBbuilder.CreateUserAsync(driver.OUName, mapperList,
                                _context, transaction,
                                driver.ConstraintOption.Value, _taskService,
                                _taskQueue, _service, domain.DomainName,
                                domain.DelegationAccountName, domain.DelegationPassword, dataTable, driver.PKName);
                        }
                        else
                        {
                            //Load 
                            var appSetting = await _context.OfficeGraphs.Where(app => app.OfficeGraphID == driver.DomainSourceID).FirstOrDefaultAsync();
                            _graphClient = new DaemonGraphBuilder()
                                .SetAppId(appSetting.ClientID)
                                .SetClientSecret(appSetting.ClientSecret)
                                .SetTenantId(appSetting.TenantID)
                                .SetAppScopes(_scopes)
                                .Build();
                            var officeUser = new OfficeUserBuilder();
                            if (driver.SyncItemTypeOption == SyncItemTypeOption.User)
                            {
                                await officeUser.CreateUserAsync(mapperList, _graphClient
                                     , _context, transaction,
                                     _taskService, _taskQueue, _service);
                            }
                            else
                            {
                                await officeUser.CreateContactAsync(mapperList, _graphClient
                                     , _context, transaction,
                                     _taskService, _taskQueue, _service,
                                     appSetting.CertificateThumbprint,
                                     appSetting.ClientID,
                                     appSetting.OrgnizationName);
                            }

                        }
                    }
                    //await UpdateSyncTransactionAsync(transaction, currentPage);
                    //Update Etl table


                    adapter.UpdateCommand = new SqlCommand($"UPDATE {driver.TableName} SET UpdateRequired=@ID WHERE {driver.PKName}=@EMPLOYEE_ID ;", connection as SqlConnection);
                    adapter.UpdateCommand.Parameters.Add("@EMPLOYEE_ID", SqlDbType.Int, 10, "EMPLOYEE_ID");
                    adapter.UpdateCommand.Parameters.Add("@ID", SqlDbType.Bit, 1, "UpdateRequired");
                    adapter.UpdateCommand.UpdatedRowSource = UpdateRowSource.None;


                    
                    // Set the batch size.  
                    adapter.UpdateBatchSize = pageSize;
                    adapter.Update(dataTable);
                    //Check again if there are any rwo to update
                    updateRequired = await TotalRowsRequireUpdate(connection, driver) > 0;
                }
                //Release the resourses
                if (connection != null)
                    connection.Dispose();
                //Now Close the transaction
                await CloseTrnasactionForNextAsync(transaction);
            }

        }



        private async Task CloseTrnasactionForNextAsync(SyncTransaction currentSync)
        {
            currentSync.SyncFinished = DateTime.Now;
            //Get Main sync driver
            var driver = await _context.SyncDrivers.FindAsync(currentSync.SyncDriverID);
            //get run at time
            var runAt = driver.RunAt.Value;
            //next run must match today
            var nextRun = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, runAt.Hour, runAt.Minute, runAt.Second);

            //Match runAt with today

            driver.SyncStatus = SyncStatus.Completed;
            if (driver.Scheduling == SchedulingOption.Dayliy)
                driver.RunAt = nextRun.AddDays(1);
            if (driver.Scheduling == SchedulingOption.Weekly)
                driver.RunAt = nextRun.AddDays(7); //week
            if (driver.Scheduling == SchedulingOption.Monthly)
                driver.RunAt = nextRun.AddMonths(1);
            driver.LastRun = DateTime.Now;
            if (driver.SyncStatus < SyncStatus.Stopped)  //Dont update the driver if stopped or deleted
                driver.SyncStatus = SyncStatus.Completed;
            _context.Entry(driver).State = EntityState.Modified;
            _context.Entry(currentSync).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Update Driver Status to runing 
        /// </summary>
        /// <param name="driver">SyncDriver</param>
        /// <returns></returns>
        private async Task UpdateDriverStatusAsync(SyncDriver driver)
        {
            //Change the status of driver only
            driver.SyncStatus = SyncStatus.Running;
            _context.Entry(driver).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async Task UpdateSyncTransactionAsync(SyncTransaction syncTransaction, int currentPage)
        {

            syncTransaction.CurrentPage = currentPage;
            //Update Trnasaction
            _context.Entry(syncTransaction).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async Task<(SyncTransaction transaction, int totalRows)> InitExistSync(SyncDriver driver,
            DbConnection connection)
        {
            int totalRows = 0;
            bool isFullSync = true;
            //Fist run the full sync if not exist

            //First check if there is a running transaction
            var existedSync = await _context.SyncTransactions.Where(s => s.SyncDriverID == driver.SyncDriverID
              && s.SyncStarted == null && s.SyncFinished == null).AsNoTracking().FirstOrDefaultAsync();
            if (existedSync != null)
            {
                if (existedSync.SyncMode == SyncMode.Full)
                    isFullSync = true;
                else
                    //Get update counts
                    isFullSync = false;
                //Set sync started date
                existedSync.SyncStarted = DateTime.Now;
                //return (existedSync, totalRows);
            }
            else
            {
                existedSync = await _context.SyncTransactions.Where(s => s.SyncDriverID == driver.SyncDriverID
                    && s.SyncStarted != null && s.SyncFinished == null).AsNoTracking().FirstOrDefaultAsync();
                if (existedSync != null)
                {
                    if (existedSync.SyncMode == SyncMode.Full)
                        isFullSync = true;   //totalRows = await TotalRowsAsync(connection, driver.TableName);
                    else
                        //Get update counts
                        isFullSync = false;  //totalRows = await TotalRowsUpdateAsync(connection, driver);
                                             //return (existedSync, totalRows);
                }
            }
            if (existedSync == null)
                return (null, 0);
            //Now check datasource
            if (driver.SyncDataSource.DbType == CL.ActiveEngine.Core.Models.DbType.API)
            {
                var dataSource = driver.SyncDataSource;
                //Get rows from api
                totalRows = await _apiReader.CountPartial(dataSource.BaseAddress, driver.TableName, driver.RunAt ?? DateTime.Now);
            }
            else
            {
                //if (isFullSync)
                //    totalRows = await TotalRowsAsync(connection, driver.TableName);
                //else
                    totalRows = await TotalRowsRequireUpdate(connection, driver);
            }
            return (existedSync, totalRows);

        }
        private async Task<(SyncTransaction transaction, int totalRows)> InitNewSync(SyncDriver driver, DbConnection connection)
        {
            int totalRows = 0;
            var dataSource = driver.SyncDataSource;
            //Fist run the full sync if not exist          
            var newSync = await _context.SyncTransactions
            .Where(s => s.SyncDriverID == driver.SyncDriverID)
            .OrderByDescending(s => s.SyncTransactionID)
            .FirstOrDefaultAsync();
            SyncMode syncMode = SyncMode.Full;//Default value;
            if (newSync == null)
            {
                if (dataSource.DbType == CL.ActiveEngine.Core.Models.DbType.API)
                {
                    totalRows = await _apiReader.CountFull(dataSource.BaseAddress, driver.TableName);
                }
                else
                    totalRows = await TotalRowsAsync(connection, driver.TableName);
                syncMode = SyncMode.Full;
            }
            else
            {
                //Create partial sync
                //Check DataSource
                if (dataSource.DbType == CL.ActiveEngine.Core.Models.DbType.API)
                {
                    totalRows = await _apiReader.CountPartial(dataSource.BaseAddress, driver.TableName, driver.LastRun.Value);
                }
                else
                    totalRows = await TotalRowsRequireUpdate(connection, driver);
                syncMode = SyncMode.Partial;
                //newSync = new SyncTransaction
                //{
                //    SyncDriverID = driver.SyncDriverID,
                //    SyncStarted = DateTime.Now,
                //    SyncMode = SyncMode.Partial,
                //    CurrentPage = 0,
                //};
            }
            newSync = new SyncTransaction
            {
                SyncDriverID = driver.SyncDriverID,
                SyncStarted = DateTime.Now,
                SyncMode = syncMode,
                CurrentPage = 0,
            };
            _context.SyncTransactions.Add(newSync);
            //await _context.SaveChangesAsync();
            return (newSync, totalRows);


        }
        public static async Task<int> TotalRowsAsync(DbConnection connection, string tableName)
        {
            object totalRows = 0;
            using (var command = connection.CreateCommand())
            {
                command.CommandText = SharedQuery.TotalRowCount(tableName);
                totalRows = await command.ExecuteScalarAsync();
            }
            return int.Parse(totalRows.ToString());
        }
        public static async Task<int> TotalRowsRequireUpdate(DbConnection connection, SyncDriver driver)
        {
            object totalRows;
            using (var command = connection.CreateCommand())
            {
                //var schema = DbFactory.CreateSchemaView(driver.SyncDataSource.DbType);
                //var parmsList = DbFactory.CreateDbParameter(driver.SyncDataSource.DbType);

                //if (driver.ToRun.HasValue) //Switch to range from-to Sync Partial
                //{
                //    command.CommandText = string.Format(schema.BetweenPaginationCountView, driver.TableName, driver.OrderByName, driver.UpdateChekerName);

                //    //Add Command Parms (From)
                //    var parms = command.CreateParameter();
                //    parms.ParameterName = parmsList.FromDate;
                //    parms.Value = driver.LastRun.Value;
                //    command.Parameters.Add(parms);
                //    //Add Command Parms (To)
                //    parms = command.CreateParameter();
                //    parms.ParameterName = parmsList.ToDate;
                //    parms.Value = driver.ToRun.Value;
                //    command.Parameters.Add(parms);
                //}
                //else
                //{

                command.CommandText = SharedQuery.TotalRowToUpdateCount(driver.TableName);
                //string.Format(schema.TotalUpdatePageCount, driver.TableName, driver.OrderByName, driver.UpdateChekerName);
                //var parms = command.CreateParameter();
                //parms.ParameterName = parmsList.LastRun;
                //parms.Value = driver.LastRun.Value.AddDays(-1);
                //command.Parameters.Add(parms);

                //}

                totalRows = await command.ExecuteScalarAsync();
            }
            return int.Parse(totalRows.ToString());
        }

    }
}
