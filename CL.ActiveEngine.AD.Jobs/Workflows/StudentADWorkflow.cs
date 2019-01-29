using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.AD.Jobs.Workflows
{
    public class StudentADWorkflow
    {
        private readonly ActiveContext _context;
        public StudentADWorkflow(ActiveContext context)
        {
            _context = context;
        }
        public async Task StartProcessingAsync()
        {
            //Load Driver
            var driver = _context.SyncDrivers.FirstOrDefault();
            //First Build the connection
            var connection =await DbFactory.CreateConnectionAsync(driver.DbType, driver.MapConnection());
            //Load the connection map
            var syncColumns = _context.ColumnAttributeMappings
                .Where(c => c.SyncDriverID == driver.SyncDriverID).ToList();
            // Get Colummns list 
            //string columnList = string.Join(",", syncColumns.Select(c => c.ColumnName).ToList());
            ////Build select statment
            //var selectQuery = $"select top 10 {columnList} from {driver.TableName}";
            //var command = connection.CreateCommand();
            //command.CommandText = selectQuery;
            //var reader = command.ExecuteReader();
            //while(reader.Read())
            //{
               
            //}
            //Build AD

        }
    }
}
