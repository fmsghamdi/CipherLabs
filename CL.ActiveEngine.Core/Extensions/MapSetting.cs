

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
        /// <summary>
        /// Map from ViewModel driver
        /// </summary>
        /// <param name="driverViewModel">SyncDriver ViewModel</param>
        /// <returns></returns>
        public static SyncDriver MapFromViewModel(this SyncDriverViewModel driverViewModel)
        {
            SyncDriver driver = new SyncDriver();
            driver.DatabaseName = driverViewModel.DatabaseName;
            driver.DbType = driverViewModel.DbType;
            driver.IntegratedSecurity = driverViewModel.IntegratedSecurity;
            driver.TableName = driverViewModel.TableName;                       
            if (driver.DbType == DbType.SQLServer)
            {
                driver.UserName = driverViewModel.SQLUserName;
                driver.Password = driverViewModel.SQLPassword;
                driver.ServerName = driverViewModel.ServerName;
            }
            else
            {
                driver.UserName = driverViewModel.OracleUserName;
                driver.Password = driverViewModel.OraclePassword;
            }
            driver.TnsConnection = driverViewModel.TnsConnection;
            driver.SyncName = driverViewModel.SyncName;
            driver.SyncDescription = driverViewModel.SyncDescription;
            driver.DbType = driverViewModel.DbType;
            return driver;
        }
       
    }
}
