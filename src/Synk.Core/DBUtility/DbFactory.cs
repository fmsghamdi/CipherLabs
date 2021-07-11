using CL.ActiveEngine.Core.Data.Automation;
using CL.ActiveEngine.Core.User;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data.Common;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models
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
            else if(databaseType==DbType.Oracle)
            {
                var connection = new OracleConnection(dbSetting.ConnectionName());
                await connection.OpenAsync();
                return connection;
            }
            return null;
        }
        public static ISchemaInformationView CreateSchemaView(DbType dataBaseType)
        {
            if (dataBaseType == DbType.SQLServer)
                return new SQLSchemaInformationView();
            else if (dataBaseType == DbType.Oracle)
                return new OracleSchemaInformationView();
            return null; //In case of more Provider
        }
        public static IDbParameter CreateDbParameter(DbType dbType)
        {
            if (dbType == DbType.SQLServer)
                return new SQLDbParameter();
            else if (dbType == DbType.Oracle)
                return new OracleDbParameter();
            return null; //In case of more Provider
        }

        public static Task CreateConnectionAsync(DbType dbType, object p)
        {
            throw new NotImplementedException();
        }

        public static IDriverSetting CreateDriverSetting(DbType dbType)
        {
            if (dbType == DbType.SQLServer)
                return new SqlDriverSetting();
            else if (dbType == DbType.Oracle)
                return new OracleDriverSetting();
            return null; //In case of more Provider
        }
    }
}
