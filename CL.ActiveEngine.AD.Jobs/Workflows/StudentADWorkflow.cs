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
        public StudentADWorkflow(ActiveContext context, ILogger<StudentADWorkflow> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task StartProcessingAsync()
        {
            _logger.LogWarning("Enter the WF");
            //Load Driver
            var driver = _context.SyncDrivers.FirstOrDefault();
            //First Build the connection
            var connection = await DbFactory.CreateConnectionAsync(driver.DbType, driver.MapConnection());
            //Load the connection map
            var syncColumns = _context.ColumnAttributeMappings;
            // Get Colummns list 
            string columnList = string.Join(",", syncColumns.Select(c => c.ColumnName).ToList());
            ////Build select statment
            //Get total row count
            int rowsCount = 10; //just for rext
            int pageSize = 5;
            int pages = (int)Math.Ceiling(rowsCount / (double)pageSize);
           
            await SaveTransactionAsync(driver,connection,0);
            Dictionary<string, List<Mapper>> mapperList = new Dictionary<string, List<Mapper>>();
            for (int i = 0; i < pages; i++)
            {
                var selectQuery = $"select {driver.PKName},{driver.EmailColumn}, {columnList} from {driver.TableName}" +
                    $" order by {driver.OrderByName} offset {i * pageSize} rows fetch next {pageSize} rows only";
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
                            columnBuilder.Append(column.Prefix);
                            columnBuilder.Append(reader[ccol]);
                            if (colIndex < cols.Count())
                                columnBuilder.Append(" ");
                            colIndex++;
                        }
                        map.ColumnValue = columnBuilder.ToString();
                        map.AttributeName = column.AttributeName;
                        userMap.Add(map);
                        //Set Email
                        map.Emiil = string.Concat(driver.EmailPrefix, reader[driver.EmailColumn], "@", driver.EmailDomain).Trim();
                        //Set Password
                        if (driver.PasswordType == PaswordTypeOption.Fixed)
                            map.Password = driver.PasswordFixedValue;
                        else
                            map.Password = string.Concat(driver.PasswordSuffix, reader[driver.PasswordSuffixValue]);
                    }
                    mapperList.Add(Guid.NewGuid().ToString(), userMap);
                }
                //Call the builder

                await UserBuilder.CreateUserAsync(driver.OUName, mapperList, _context);
            }
        }

        private async Task SaveTransactionAsync(SyncDriver driver,DbConnection connection,int currentPage)
        {
            //Save Trnsaction based on driver id
            int totalCounts = 0;
            var syncTransaction = await _context.SyncTransactions
                .Where(s => s.SyncDriverID == driver.SyncDriverID && s.SyncMode == SyncMode.Full)
                .FirstOrDefaultAsync();
            if (syncTransaction != null)  //now need to check if completed or not
            {
                if (syncTransaction.TotalCounts == syncTransaction.SuccessSync)
                {
                    //Thats mean we need to run partial Sync
                    //Call total count
                    totalCounts = await TotalRowsAsync(connection, driver.TableName);
                    syncTransaction.TotalCounts = totalCounts;
                    _context.Entry(syncTransaction).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    
                }
            }
            else
            {
                totalCounts = await TotalRowsAsync(connection, driver.TableName);
                //mean we need to run a full sync
                syncTransaction = new SyncTransaction
                {
                    SyncDriverID = driver.SyncDriverID,
                    FailedSync = 0,
                    SuccessSync = 0,
                    SyncStarted = DateTime.Now,
                    TotalCounts = totalCounts,
                    CurrentPage = currentPage,
                    SyncMode=SyncMode.Full
                };
                 _context.SyncTransactions.Add(syncTransaction);
            }
            await _context.SaveChangesAsync();

        }

        public async Task<int> TotalRowsAsync(DbConnection connection, string tableName)
        {
            object totalRows;
            using (var command = connection.CreateCommand())
            {
                command.CommandText = $"select count(1) from {tableName}";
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
        public dynamic Emiil { get; set; }
        public dynamic Password { get; set; }
    }

}
