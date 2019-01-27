

using CL.ActiveEngine.Core.Models;

namespace CL.ActiveEngine.Core.Extensions
{
    //Map database settings to row settings
    public static class MapSetting
    {
        public static IDbSetting MapConnection(this SyncDriver driver)
        {
            if(driver.DbType==DbType.SQLServer)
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
            return null;
        }
    }
}
