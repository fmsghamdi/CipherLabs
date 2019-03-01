using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.User;

namespace CL.ActiveEngine.Core.User
{
    public class SqlDriverSetting : IDriverSetting
    {
        /// <summary>
        /// Get The Table List belong to Db Driver
        /// </summary>
        /// <param name="syncDriver"></param>
        /// <returns></returns>
        public async Task<IList<DbTable>> GetDbTableAsync(SyncDriver syncDriver)
        {
            var sqlSetting = syncDriver.MapConnection();
            var connection = await DbFactory.CreateConnectionAsync(DbType.SQLServer, sqlSetting);
            var command = connection.CreateCommand();
            command.CommandText = DbFactory.CreateSchemaView(DbType.SQLServer).SchemaTableView;
            var reader = await command.ExecuteReaderAsync();
            List<DbTable> tableList = new List<DbTable>();
            while (reader.Read())
            {
                tableList.Add(new DbTable
                {
                    TableName = reader["TABLE_NAME"]?.ToString()
                });
            }
            return tableList;
        }
    }
}
