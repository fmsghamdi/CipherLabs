using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.DBUtility;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Packages.Pagination;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data.Common;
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
        private ILogger _logger;
        private readonly ILoggerFactory _loggerFactory;
        public DbUserWF(ActiveContext context, ILoggerFactory loggerFacotry)
        {
            _context = context;
            _logger = loggerFacotry.CreateLogger("CL.ActiveEngine.AD.Jobs.Workflows.StudentADWorkflow");
            //Assign logger factry to use it inside AD Builder
            _loggerFactory = loggerFacotry;
        }
        public async Task StartProcessingAsync()
        {
            _logger.LogWarning("Enter the WF");
            //Load Driver Only one right now

            //Check the driver status
            var driver = await _context.SyncDrivers
                .Where(s => s.SyncStatus == SyncStatus.Configured
                || s.SyncStatus == SyncStatus.Completed).AsNoTracking()
                .FirstOrDefaultAsync();

            if (driver == null) //Check if there is running sync driver
            {
                driver = _context.SyncDrivers.Where(s => s.SyncStatus == SyncStatus.Running).AsNoTracking().FirstOrDefault();
                if (driver == null)
                    return;
            }
            else
            if (DateTime.Now < driver.RunAt) //Means sync timde did not come yet
                return;

            //Its must runing
            await UpdateDriverStatusAsync(driver);

            //First Build the connection
            var connection = await DbFactory.CreateConnectionAsync(driver.DbType, driver.MapConnection());
            //Gt the schema


            //Load the connection columns
            var syncColumns = _context.ColumnAttributeMappings.Where(c => c.SyncDriverID == driver.SyncDriverID).ToList();

            // Get Colummns list dynamic
            string columnList = string.Join(",", syncColumns
                .Where(c => c.DynamicType == true 
                && c.ColumnName!=driver.PKName 
                && c.ColumnName!=driver.OrderByName
                &&c.ColumnName!=driver.UpdateChekerName
                &&c.ColumnName!=driver.PasswordSuffix
                )
                .Select(c => c.ColumnName).ToList()); //Load only dynamic data

            //Get Columns list fixed
            var fixedColumns = syncColumns.Where(c => c.DynamicType == false).ToList();

            //Load Latest Sync
            var (transaction, totalRows) = await InitTransactionSync(driver, connection);

            //Declare Db columns and AD attribute
            Dictionary<string, List<Mapper>> mapperList = new Dictionary<string, List<Mapper>>();
            //Declare Variables
            int lastPageSyncIndex = transaction.CurrentPage, take = 0, skip = 0, pages = 0, pageSize;

            pageSize = 1000;
            pages = Calculator.TotalPages(pageSize, totalRows);
            for (int currentPage = lastPageSyncIndex; currentPage < pages; currentPage++)
            {
                //var command = connection.CreateCommand();
                //string selectQuery = "";
                //if (driver.DbType == DbType.SQLServer) //if email not exist set value to 0
                //{
                //    if (transaction.SyncMode == SyncMode.Full) //Important for query
                //        selectQuery = string.Format(dbSchema.PaginationView, driver.PKName, columnList, driver.PasswordSuffixValue, driver.TableName, driver.OrderByName, currentPage, pageSize, driver.PasswordSuffixValue);
                //    else
                //        selectQuery = string.Format(dbSchema.UpdatePaginationView, driver.PKName
                //            , columnList, driver.PasswordSuffixValue, driver.TableName, driver.OrderByName, driver.LastRun, driver.UpdateChekerName, currentPage, pageSize);
                //}
                //else
                //{
                //    //need some work for oracle
                //    if (currentPage == 0)
                //    {
                //        skip = currentPage * pageSize;
                //        take = pageSize;
                //    }
                //    else
                //    {
                //        skip = (currentPage * pageSize) + 1;
                //        take = pageSize * (currentPage + 1);
                //    }
                //    if (transaction.SyncMode == SyncMode.Full)
                //        selectQuery = string.Format(dbSchema.PaginationView, driver.PKName, columnList, driver.PasswordSuffixValue, driver.TableName, driver.OrderByName, skip, take, driver.PasswordSuffixValue);
                //    else
                //    {
                //        selectQuery = string.Format(dbSchema.UpdatePaginationView, driver.PKName, columnList, driver.PasswordSuffixValue,
                //            driver.TableName, driver.OrderByName, skip, take, driver.OrderByName, driver.UpdateChekerName);
                //        command = connection.CreateCommand();
                //        var parms = command.CreateParameter();
                //        parms.ParameterName = ":date_time";
                //        parms.Value = driver.LastRun;
                //        command.Parameters.Add(parms);

                //    }
                //}


                //command.CommandText = selectQuery;
                PaginationSettingBuilder builder = new PaginationSettingBuilder();
                var paginationSettings = builder.SetColumnList(columnList)
                    .SetDriver(driver)
                    .SetPageSize(1000)
                    .SetTransactionPage(transaction.CurrentPage)
                    .SetTransactionType(transaction.SyncMode)
                    .Build();

                var paginationData = PaginationFactory.CreateDataPagination(driver.DbType, connection.CreateCommand());
                var commandDb = paginationData.CreateDataPage(paginationSettings);
                var reader = await commandDb.ExecuteReaderAsync();
                mapperList.Clear();

                while (reader.Read())
                {
                    List<Mapper> userMap = new List<Mapper>();

                    foreach (var column in syncColumns)
                    {
                        Mapper map = new Mapper();
                        StringBuilder columnBuilder = new StringBuilder();
                        var cols = column.ColumnName.Split(',');
                        int colIndex = 1;
                        foreach (var ccol in cols)
                        {
                            if (column.DynamicType == true) //Mean value from db
                            {
                                columnBuilder.Append(column.Prefix);
                                columnBuilder.Append(reader[ccol]);
                                if (colIndex < cols.Count())
                                    columnBuilder.Append(" ");
                                colIndex++;
                            }
                            else //static Value
                            {
                                columnBuilder.Append(ccol);
                            }
                        }
                        map.ColumnValue = columnBuilder.ToString() + column.PostFix ?? ""; ;
                        map.AttributeName = column.AttributeName;
                        userMap.Add(map);
                        //Set Password
                        if (driver.PasswordType == PaswordTypeOption.Fixed)
                            map.Password = driver.PasswordFixedValue;
                        else
                            map.Password = string.Concat(driver.PasswordSuffix, reader[driver.PasswordSuffixValue]);
                    }
                    //Check if mapper contain the same key
                    if (!mapperList.ContainsKey(reader[driver.PKName].ToString()))
                        mapperList.Add(reader[driver.PKName].ToString(), userMap);
                }
                //Call the builder
                //var builder = new UserBuilder(_loggerFactory);
                //builder.CreateUserAsync(driver.OUName, driver.LastRun, mapperList, _context, transaction);
                await UpdateSyncTransactionAsync(transaction, connection, currentPage);
            }
            //Now Close the transaction
            await CloseTrnasactionForNextAsync(transaction);
        }

        private async Task CloseTrnasactionForNextAsync(SyncTransaction currentSync)
        {
            currentSync.SyncFinished = DateTime.Now;
            //Get Main sync driver
            var driver = await _context.SyncDrivers.FindAsync(currentSync.SyncDriverID);
            driver.SyncStatus = SyncStatus.Completed;
            driver.SyncStatus = SyncStatus.Running;
            if (driver.Scheduling == SchedulingOption.Dayliy)
                driver.RunAt = driver.RunAt.Value.AddDays(1);
            if (driver.Scheduling == SchedulingOption.Weekly)
                driver.RunAt = driver.RunAt.Value.AddDays(7); //week
            if (driver.Scheduling == SchedulingOption.Monthly)
                driver.RunAt = driver.RunAt.Value.AddMonths(1);
            driver.LastRun = DateTime.Now;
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

        private async Task<(SyncTransaction transaction, int totalRows)> InitTransactionSync(SyncDriver driver, DbConnection connection)
        {
            int objectCounts = 0;
            //Get the partial if exist
            var partialSync = _context.SyncTransactions
                .Where(sync => sync.SyncMode == SyncMode.Partial && !sync.SyncFinished.HasValue)
                .OrderByDescending(sync => sync.SyncTransactionID)
                .AsNoTracking()
                .FirstOrDefault();

            if (partialSync != null)
            {
                return (partialSync, objectCounts = partialSync.TotalCounts);
            }

            //Check if full method completed
            var fullSync = await _context.SyncTransactions
                .AsNoTracking()
                .Where(s => s.SyncDriverID == driver.SyncDriverID && s.SyncMode == SyncMode.Full)
                .FirstOrDefaultAsync();

            if (fullSync != null && fullSync.SyncFinished.HasValue) //Mean create a partial sync
            {
                //Set update total roiws 
                objectCounts = await TotalRowsUpdateAsync(connection, driver);
                partialSync = new SyncTransaction
                {
                    SyncDriverID = driver.SyncDriverID,
                    SyncStarted = DateTime.Now,
                    SyncMode = SyncMode.Partial,
                    CurrentPage = 0,
                    TotalCounts = objectCounts
                };
                _context.SyncTransactions.Add(partialSync);
                await _context.SaveChangesAsync();
                return (partialSync, objectCounts);
            }
            else
            {
                if (fullSync != null && !fullSync.SyncFinished.HasValue)
                    return (fullSync, fullSync.TotalCounts);

                //Count the total of rows
                objectCounts = await TotalRowsAsync(connection, driver.TableName);
                //mean we need to run a full sync
                fullSync = new SyncTransaction
                {
                    SyncDriverID = driver.SyncDriverID,
                    SyncStarted = DateTime.Now,
                    TotalCounts = objectCounts,
                    CurrentPage = 0,
                    SyncMode = SyncMode.Full
                };
                _context.SyncTransactions.Add(fullSync);
                await _context.SaveChangesAsync();
                return (fullSync, objectCounts);
            }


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
                var schema = DbFactory.CreateSchemaView(driver.DbType);
                if (driver.DbType == DbType.SQLServer)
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
    }

    public class Mapper
    {
        public dynamic ColumnValue { get; set; }
        public dynamic AttributeName { get; set; }
        public dynamic Prefix { get; set; }
        public dynamic Password { get; set; }
    }
}
