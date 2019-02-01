using CL.ActiveEngine.AD.Jobs.ActiveDirectoryBuilder;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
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
            var connection = await DbFactory.CreateConnectionAsync(driver.DbType, driver.MapConnection());
            //Load the connection map
            var syncColumns = _context.ColumnAttributeMappings;
            // Get Colummns list 
            string columnList = string.Join(",", syncColumns.Select(c => c.ColumnName).ToList());
            ////Build select statment
            var selectQuery = $"select top 1 {columnList} from {driver.TableName}";
            var command = connection.CreateCommand();
            command.CommandText = selectQuery;
            var reader = command.ExecuteReader();
            List<Mapper> mapperList = new List<Mapper>();
            while (reader.Read())
            {
                foreach (var column in syncColumns)
                {
                    StringBuilder columnBuilder = new StringBuilder();
                    Mapper map = new Mapper();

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
                    mapperList.Add(map);

                    //Mapper map = new Mapper();
                    //map.ColumnName = reader[name.ColumnName];
                    //map.AttributeName = reader[name.AttributeName];
                    //map.Prefix = reader["Prefix"];
                    //mapperList.Add(map);
                }
            }
            //Build AD
            //Set mapping options
            SyncSettingViewModel setting = new SyncSettingViewModel();
            setting.PasswordFixedValue = driver.PasswordFixedValue;
            setting.PasswordType = driver.PasswordType;
            setting.PasswordSuffix = driver.PasswordSuffix;
            setting.PasswordSuffixValue = driver.PasswordSuffixValue;
            //Now Call the builder
            UserBuilder builder = new UserBuilder(driver.OUName);
            builder.CreateUser(mapperList, setting);
        }
    }
    public class Mapper
    {
        public dynamic ColumnValue { get; set; }
        public dynamic AttributeName { get; set; }
        public dynamic Prefix { get; set; }
    }

}
