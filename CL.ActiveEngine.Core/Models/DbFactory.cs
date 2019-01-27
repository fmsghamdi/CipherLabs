using System.Data.Common;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Factory
{
    /// <summary>
    /// A Datbase factory to create a connection based on ConnectionType
    /// </summary>
    public class DbFactory
    {
        public static async Task<DbConnection> CreateConnectionAsync(DbType databaseType, IDbSetting dbSetting)
        {
            if (databaseType == DbType.SQLServer) //Sql server
            {
                var connection=new SqlConnection(dbSetting.ConnectionName());
                await connection.OpenAsync();
                return connection;
            }
            return null;
        }
        public static SqlSetting GetSqlSetting()
        {
            return new SqlSetting();
        }
    }
}
