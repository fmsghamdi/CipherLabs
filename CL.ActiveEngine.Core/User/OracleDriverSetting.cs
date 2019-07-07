using CL.ActiveEngine.Core.Extensions;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.User;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.User
{
    public class OracleDriverSetting : IDriverSetting
    {
        public async Task<IList<DataSourceTable>> GetDbTableAsync(SyncDriver syncDriver)
        {
            var oracleSetting = syncDriver.MapConnection();
            var connection = await DbFactory.CreateConnectionAsync(DbType.Oracle, oracleSetting);
            var command = connection.CreateCommand();
            command.CommandText = DbFactory.CreateSchemaView(DbType.Oracle).SchemaTableView;
            //var ownerParm = command.CreateParameter();
            //ownerParm.ParameterName = DbFactory.CreateDbParameter(DbType.Oracle).OwnerName;
            //ownerParm.Value = syncDriver.UserName.ToUpper();
            //command.Parameters.Add(ownerParm);
            var reader = await command.ExecuteReaderAsync();
            List<DataSourceTable> tableList = new List<DataSourceTable>();
            while (reader.Read())
            {
                tableList.Add(new DataSourceTable
                {
                    TableName = reader["TABLE_NAME"]?.ToString()
                });
            }
            return tableList;
        }
    }
}
