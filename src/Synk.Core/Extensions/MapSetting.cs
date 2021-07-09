

using CL.ActiveEngine.Core.Drivers;
using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Synchronize;
using CL.ActiveEngine.Core.Package.Pagination;
using CL.ActiveEngine.Core.ViewModel;

namespace CL.ActiveEngine.Core.Extensions
{
    //Map database settings to row settings
    public static class MapSetting
    {
        public static IDbSetting MapConnection(this SyncDriver driver)
        {
            if(driver.SyncDataSource.DbType==DbType.SQLServer)
            {
                return new SqlSetting
                {
                    DataBaseName = driver.SyncDataSource.DatabaseName,
                    IntegratedSecurity = driver.SyncDataSource.IntegratedSecurity,
                    Password = driver.SyncDataSource.Password,
                    ServerName = driver.SyncDataSource.ServerName,
                    UserName = driver.SyncDataSource.UserName
                };
            }
            if(driver.SyncDataSource.DbType==DbType.Oracle)
            {
                return new OracleSetting
                {
                    Passowrd = driver.SyncDataSource.Password,
                    TnsName = driver.SyncDataSource.TnsConnection,
                    UserName = driver.SyncDataSource.UserName
                };
            }
            return null;
        }
        public static IDbSetting MapConnection(this SyncDataSource driver)
        {
            if (driver.DbType == DbType.SQLServer)
            {
                return new SqlSetting
                {
                    DataBaseName = driver.DatabaseName,
                    IntegratedSecurity = driver.IntegratedSecurity,
                    Password = driver.Password,
                    ServerName = driver.ServerName,
                    UserName = driver.UserName
                };
            }
            if (driver.DbType == DbType.Oracle)
            {
                return new OracleSetting
                {
                    Passowrd = driver.Password,
                    TnsName = driver.TnsConnection,
                    UserName = driver.UserName
                };
            }
            return null;
        }       
       
    }
}
