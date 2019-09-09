using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Data.Automation;
using CL.ActiveEngine.Core.DBUtility;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Package.Pagination;
using CL.ActiveEngine.Workflow.ADSync.Utility;
using CL.Entity.SyncAD;
using CL.Events.Core;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync
{
    /// <summary>
    /// Worklfow to manage Sync between users from Database to Active Directory
    /// </summary>
    public class DbUserWF
    {
        private readonly ActiveContext _context;
        public DbUserWF(ActiveContext context)
        {
            _context = context;
        }
        public async Task StartProcessingAsync()
        {

            //Load Driver Only one right now
            //Define Password generator
            var generator = PasswordFactory.CreatePasswordGenerator();
            //Check the driver status
            var driverList = await _context.SyncDrivers.Include(s => s.SyncDataSource)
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
                //First Build the connection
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
                string columnList = string.Join(",", syncColumns.Where(c => c.DynamicType == true).Select(c => c.ColumnName).Distinct().ToList()); //Load only dynamic data

                //Get Columns list fixed
                var fixedColumns = syncColumns.Where(c => c.DynamicType == false).ToList();



                //Declare Db columns and AD attribute
                Dictionary<string, BasicData> mapperList = new Dictionary<string, BasicData>();
                //Declare Variables
                int lastPageSyncIndex = transaction.CurrentPage, pages = 0, pageSize;

                pageSize = 1000;
                pages = Calculator.TotalPages(pageSize, totalRows);
                //Load event data
                var eventData = await _context.SyncEvents.Where(e => e.SyncDriverID == driver.SyncDriverID).FirstOrDefaultAsync();
                //init event builder
                EventBuilder eventBuilder = null;
                //Item Validation flag

                if (eventData != null)
                {
                    eventBuilder = new EventBuilder();
                    eventBuilder.SetAssemblyName(eventData.EventPath, eventData.NameSpace);
                }
                for (int currentPage = lastPageSyncIndex; currentPage <= pages; currentPage++)
                {

                    PaginationSettingBuilder builder = new PaginationSettingBuilder();
                    var paginationSettings = builder.SetColumnList(columnList)
                        .SetDriver(driver)
                        .SetPageSize(pageSize)
                        .SetTransactionPage(currentPage)
                        .SetTransactionType(transaction.SyncMode)
                        .Build();

                    var paginationData = PaginationFactory.CreateDataPagination(driver.SyncDataSource.DbType, connection.CreateCommand());
                    var commandDb = paginationData.CreateDataPage(paginationSettings);
                    //Clear mapper list for each sync driver
                    mapperList.Clear();

                    await SetItemDataAsync(driver, transaction.SyncTransactionID, syncColumns, mapperList, commandDb,generator);

                    //Release the resourses;         
                    paginationData.Dispose();
                    commandDb.Dispose();
                    //Create User builder
                    var userBbuilder = new UserBuilder();
                    var lest = mapperList;
                    //Create instance
                    if (mapperList.Count > 0)
                        userBbuilder.CreateUserAsync(driver.OUName, driver.LastRun, mapperList, _context, transaction, eventBuilder, driver.ConstraintOption.Value);
                    await UpdateSyncTransactionAsync(transaction, connection, currentPage);
                }
                //Release the resourses

                connection.Dispose();
                //Now Close the transaction
                await CloseTrnasactionForNextAsync(transaction);
            }

        }

        private async Task SetItemDataAsync(SyncDriver driver, int transactionID, List<ColumnAttributeMapping> syncColumns, Dictionary<string, BasicData> mapperList, DbCommand command,PasswordGenerator generator)
        {
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (reader.Read())
                {
                    //Reset flag
                    bool ItemValid = true;
                    BasicData basicData = new BasicData();
                    basicData.Items = new List<DbMapperAD>();

                    foreach (var column in syncColumns)
                    {
                        DbMapperAD map = new DbMapperAD();
                        StringBuilder columnBuilder = new StringBuilder();
                        var cols = column.ColumnName.Split(',');
                        int colIndex = 1;
                        foreach (var ccol in cols)
                        {

                            if (column.DynamicType == true) //Mean value from db
                            {
                                var itemValue = reader[ccol] as string;
                                //Check the length
                                if (itemValue != null && column.MinLength.HasValue && itemValue.Length < column.MinLength)
                                {
                                    ItemValid = false;
                                    UpdateLogsAsync(_context, transactionID, reader[driver.PKName].ToString(), ActionTypeOption.Policy,
                                        $"The Value of {column.ItemName} less than ploicy= {column.MinLength}");
                                    break;
                                }
                                columnBuilder.Append(column.Prefix);
                                columnBuilder.Append(reader[ccol]);
                                //Append the values of each col in seprate
                                if (cols.Count() > 1)
                                    map.AddItem(ccol, reader[ccol]);
                                if (colIndex < cols.Count())
                                    columnBuilder.Append(" ");
                                colIndex++;
                            }
                            else //static Value
                            {
                                columnBuilder.Append(ccol);
                            }
                        }
                        //check if valid or not
                        if (!ItemValid)
                        {

                            //remove object of map
                            basicData.Items.Remove(map);
                            //exist the loop
                            break;
                        }
                        if (column.TitleCase)
                            map.ColumnValue = CultureInfo.CurrentCulture.TextInfo.ToTitleCase((columnBuilder.ToString() + column.PostFix ?? ""));
                        else
                            map.ColumnValue = columnBuilder.ToString() + column.PostFix ?? "";
                        map.AttributeName = column.AttributeName;
                        map.ItemName = column.ItemName;
                        basicData.Items.Add(map);

                        //Set Password
                        if (driver.PasswordType == PaswordTypeOption.Fixed)
                            basicData.Password = driver.PasswordFixedValue;
                        else if (driver.PasswordType == PaswordTypeOption.Pattern)
                            basicData.Password = string.Concat(driver.PasswordSuffix, reader[driver.PasswordSuffixValue]);
                        else
                        {

                            basicData.Password = generator.Next();
                        }

                    }
                    if (!mapperList.ContainsKey(reader[driver.PKName].ToString()) && ItemValid)
                        mapperList.Add(reader[driver.PKName].ToString(), basicData);
                  
                }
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

        private async Task UpdateSyncTransactionAsync(SyncTransaction syncTransaction, DbConnection connection, int currentPage)
        {

            syncTransaction.CurrentPage = currentPage;
            //Update Trnasaction
            _context.Entry(syncTransaction).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async Task<(SyncTransaction transaction, int totalRows)> InitExistSync(SyncDriver driver, DbConnection connection)
        {
            int totalRows = 0;
            //Fist run the full sync if not exist

            //First check if there is a running transaction
            var existedSync = await _context.SyncTransactions.Where(s => s.SyncDriverID == driver.SyncDriverID
              && s.SyncStarted == null && s.SyncFinished == null).AsNoTracking().FirstOrDefaultAsync();
            if (existedSync != null)
            {
                if (existedSync.SyncMode == SyncMode.Full)
                    totalRows = await TotalRowsAsync(connection, driver.TableName);
                else
                    //Get update counts
                    totalRows = await TotalRowsUpdateAsync(connection, driver);
                //Set sync started date
                existedSync.SyncStarted = DateTime.Now;
                return (existedSync, totalRows);
            }
            existedSync = await _context.SyncTransactions.Where(s => s.SyncDriverID == driver.SyncDriverID
                && s.SyncStarted != null && s.SyncFinished == null).AsNoTracking().FirstOrDefaultAsync();
            if (existedSync != null)
            {
                if (existedSync.SyncMode == SyncMode.Full)
                    totalRows = await TotalRowsAsync(connection, driver.TableName);
                else
                    //Get update counts
                    totalRows = await TotalRowsUpdateAsync(connection, driver);
                return (existedSync, totalRows);
            }
            return (null, 0);

        }
        private async Task<(SyncTransaction transaction, int totalRows)> InitNewSync(SyncDriver driver, DbConnection connection)
        {
            int totalRows = 0;
            //Fist run the full sync if not exist          
            var newSync = await _context.SyncTransactions
            .Where(s => s.SyncDriverID == driver.SyncDriverID)
            .OrderByDescending(s => s.SyncTransactionID)
            .FirstOrDefaultAsync();
            if (newSync == null)
            {
                totalRows = await TotalRowsAsync(connection, driver.TableName);
                newSync = new SyncTransaction
                {
                    SyncDriverID = driver.SyncDriverID,
                    SyncStarted = DateTime.Now,
                    CurrentPage = 0,
                    SyncMode = SyncMode.Full
                };
                _context.SyncTransactions.Add(newSync);
                return (newSync, totalRows);
            }
            else
            {
                //Create partial sync
                totalRows = await TotalRowsUpdateAsync(connection, driver);
                newSync = new SyncTransaction
                {
                    SyncDriverID = driver.SyncDriverID,
                    SyncStarted = DateTime.Now,
                    SyncMode = SyncMode.Partial,
                    CurrentPage = 0,
                };
                _context.SyncTransactions.Add(newSync);
                //await _context.SaveChangesAsync();
                return (newSync, totalRows);
            }
            //Run full sync if none of above exist





        }
        public async Task<int> TotalRowsAsync(DbConnection connection, string tableName)
        {
            object totalRows = 0;
            using (var command = connection.CreateCommand())
            {
                command.CommandText = $"select count(1) from {tableName}";
                totalRows = await command.ExecuteScalarAsync();
            }
            return int.Parse(totalRows.ToString());
        }
        public async Task<int> TotalRowsUpdateAsync(DbConnection connection, SyncDriver driver)
        {
            object totalRows;
            using (var command = connection.CreateCommand())
            {
                var schema = DbFactory.CreateSchemaView(driver.SyncDataSource.DbType);
                if (driver.SyncDataSource.DbType == DbType.SQLServer)
                {
                    command.CommandText = string.Format(schema.TotalUpdatePageCount, driver.TableName, driver.OrderByName, driver.LastRun, driver.UpdateChekerName);
                }
                else
                {
                    command.CommandText = string.Format(schema.TotalUpdatePageCount, driver.TableName);
                    var parms = command.CreateParameter();
                    parms.ParameterName = ":date_time";
                    parms.Value = driver.LastRun;
                    command.Parameters.Add(parms);

                }
                totalRows = await command.ExecuteScalarAsync();
            }
            return int.Parse(totalRows.ToString());
        }
        private void UpdateLogsAsync(ActiveContext context, int transactionID, string key, ActionTypeOption actionType, string message, Dictionary<string, object> userData = null)
        {
            context.SyncLogs.Add(new SyncLog
            {
                CreateAt = DateTime.Now,
                Message = message ?? "Item Successfully Synced ",
                ActionType = actionType,
                ItemID = key,
                SyncTransactionID = transactionID,
                Data = userData != null ? JsonConvert.SerializeObject(userData) : null
            });

        }
    }


}
