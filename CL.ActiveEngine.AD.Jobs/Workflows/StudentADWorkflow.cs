using CL.ActiveEngine.AD.Jobs.ActiveDirectoryBuilder;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.AD.Jobs.Workflows
{
    public class StudentADWorkflow
    {
        private readonly ActiveContext _context;
        private ILogger _logger;
        private ILoggerFactory _loggerFactory;
        public StudentADWorkflow(ActiveContext context, ILoggerFactory logger)
        {
            _context = context;
            _loggerFactory = logger;
            _logger = logger.CreateLogger("CL.ActiveEngine.AD.Jobs.Workflows.StudentADWorkflow");
        }
        public async Task StartProcessingAsync()
        {
            _logger.LogWarning("Enter the WF");
            //Load Driver
            var driver = _context.SyncDrivers.AsNoTracking().FirstOrDefault();

            //First Build the connection
            var connection = await DbFactory.CreateConnectionAsync(driver.DbType, driver.MapConnection());
            var dbSchema = DbFactory.CreateSchemaView(driver.DbType);
            //Load the connection map
            var syncColumns = _context.ColumnAttributeMappings.Where(c => c.SyncDriverID == driver.SyncDriverID).ToList();
            // Get Colummns list 
            string columnList = string.Join(",", syncColumns.Where(c => c.DynamicType == true).Select(c => c.ColumnName).ToList()); //Load only dynamic data
            var fixedColumns = syncColumns.Where(c => c.DynamicType == false).ToList(); //Load only static values
            ////Build select statment
            //Get total row count
            int rowsCount = await TotalRowsAsync(connection, driver.TableName); //just for rext
            int pageSize = 100;
            int pages = (int)Math.Ceiling(rowsCount / (double)pageSize);

            var currentSync = await InitTransactionSync(driver, connection);
            Dictionary<string, List<Mapper>> mapperList = new Dictionary<string, List<Mapper>>();
            int lastPageSyncIndex = currentSync.CurrentPage, take = 0, skip = 0;
            //Check if sync 
            await CalculateTheSyncPageAsync(lastPageSyncIndex,pageSize,driver);
            await UpdateDriverStatusAsync(driver);
            for (int currentPage = lastPageSyncIndex; currentPage < pages; currentPage++)
            {

                string selectQuery = "";
                if (driver.DbType == DbType.SQLServer) //if email not exist set value to 0
                    selectQuery = string.Format(dbSchema.PaginationView, driver.PKName, columnList, driver.PasswordSuffixValue, driver.TableName, driver.OrderByName, currentPage, pageSize, driver.PasswordSuffixValue);
                else
                { //need some work for oracle
                    if (currentPage == 0)
                    {
                        skip = currentPage * pageSize;
                        take = pageSize;
                    }
                    else
                    {
                        skip = (currentPage * pageSize) + 1;
                        take = pageSize * (currentPage + 1);
                    }
                    _logger.LogInformation("Skip {skip} and Take {Take}", skip, take);
                    selectQuery = string.Format(dbSchema.PaginationView, driver.PKName, columnList, driver.PasswordSuffixValue, driver.TableName, driver.OrderByName, skip, take, driver.PasswordSuffixValue);
                }

                var command = connection.CreateCommand();
                command.CommandText = selectQuery;
                var reader = command.ExecuteReader();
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
                var builder = new UserBuilder(_loggerFactory);
                await builder.CreateUserAsync(driver.OUName, mapperList, _context, currentSync);
                await UpdateSyncTransactionAsync(currentSync, connection, currentPage, pages);
            }
        }

        private async Task CalculateTheSyncPageAsync(int lastPageSyncIndex, int pageSize, SyncDriver driver)
        {
            var mainTransatction =await _context.SyncTransactions
                .Where(sync => sync.SyncDriverID == driver.SyncDriverID).FirstOrDefaultAsync();
            if(lastPageSyncIndex>0) //mean sync exist or stopped before complete
            {
                var previousPage = (lastPageSyncIndex - 1) * pageSize;
                //update current sync size
                mainTransatction.SuccessSync = previousPage;
                _context.Entry(mainTransatction).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Update Driver Status to runing 
        /// </summary>
        /// <param name="driver">SyncDriver</param>
        /// <returns></returns>
        private async Task UpdateDriverStatusAsync(SyncDriver driver)
        {
            driver.SyncStatus = SyncStatus.Running;
            _context.Entry(driver).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async Task UpdateSyncTransactionAsync(SyncTransaction syncTransaction, DbConnection connection, int currentPage, int totalPage)
        {
            var driver = await _context.SyncDrivers.FindAsync(syncTransaction.SyncDriverID);
            driver.LastRun = DateTime.Now;
            //Now check if the total sync equal sucess sync
            if (syncTransaction.CurrentPage == totalPage)
            {
                //We need to close this sync and start new one
                syncTransaction.SyncFinished = DateTime.Now;
                driver.SyncStatus = SyncStatus.Completed;
            }
            syncTransaction.CurrentPage = currentPage;
            //Update Trnasaction
            _context.Entry(syncTransaction).State = EntityState.Modified;
            _context.Entry(driver).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async Task<SyncTransaction> InitTransactionSync(SyncDriver driver, DbConnection connection)
        {
            //Get the partial
            var partialSync = _context.SyncTransactions
                .Where(sync => sync.SyncMode == SyncMode.Partial).AsNoTracking()
                .OrderByDescending(sync => sync.SyncDriverID).FirstOrDefault();
            if (partialSync != null)
            {
                return partialSync;
            }

            //Save Trnsaction based on driver id
            int totalCounts = 0;
            var fullSync = await _context.SyncTransactions
                .AsNoTracking()
                .Where(s => s.SyncDriverID == driver.SyncDriverID && s.SyncMode == SyncMode.Full)
                .FirstOrDefaultAsync();
            if (fullSync != null)  //now need to check if completed or not
            {
                if (fullSync.SuccessSync == fullSync.TotalCounts)
                {
                    //Count the insert or update date
                    totalCounts = await TotalRowsUpdateAsync(connection, driver);
                    //Mean we need to create partial sync 
                    partialSync = new SyncTransaction
                    {
                        SyncDriverID = driver.SyncDriverID,
                        FailedSync = 0,
                        SuccessSync = 0,
                        SyncStarted = DateTime.Now,
                        TotalCounts = totalCounts,
                        CurrentPage = 0,
                        SyncMode = SyncMode.Partial
                    };
                    _context.SyncTransactions.Add(partialSync);
                    await _context.SaveChangesAsync();
                    return partialSync;
                }
                else
                    return fullSync;
            }
            else
            {
                //Count the total of rows
                totalCounts = await TotalRowsAsync(connection, driver.TableName);
                //mean we need to run a full sync
                fullSync = new SyncTransaction
                {
                    SyncDriverID = driver.SyncDriverID,
                    FailedSync = 0,
                    SuccessSync = 0,
                    SyncStarted = DateTime.Now,
                    TotalCounts = totalCounts,
                    CurrentPage = 0,
                    SyncMode = SyncMode.Full
                };
                _context.SyncTransactions.Add(fullSync);
                await _context.SaveChangesAsync();
                return fullSync;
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
                command.CommandText = $"select count(1) from {driver.TableName} where {driver.OrderByName} > '{driver.LastRun}'" +
                    $" or ({driver.UpdateChekerName} is not null and {driver.UpdateChekerName}> '{driver.LastRun}' )";
                totalRows = await command.ExecuteScalarAsync();
            }
            return (int)totalRows;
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
