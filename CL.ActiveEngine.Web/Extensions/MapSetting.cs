using CL.ActiveEngine.Web.Factory;
using CL.ActiveEngine.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Web.Extensions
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
