using CL.ActiveEngine.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Package.Pagination
{
    //Build pagination setting 
    public class PaginationSettingBuilder
    {
        private readonly PaginationSetting setting;
        public PaginationSettingBuilder()
        {
            setting = new PaginationSetting();
        }
        public PaginationSettingBuilder SetDriver(SyncDriver driver)
        {
          
                //setting.ColumnsName
            setting.DriverType = driver.SyncDataSource.DbType;
            setting.OrderByName = driver.OrderByName;
            setting.LastRun = driver.LastRun;
            setting.ToRun = driver.ToRun;
            setting.UpdateByName = driver.UpdateChekerName;
            setting.PasswordSuffixName = driver.PasswordSuffixValue;
            setting.PkName = driver.PKName; 
            setting.TableName = driver.TableName;
            return this;
        }      
        public PaginationSettingBuilder SetPageSize(int pageSize)
        {
            setting.pageSize = pageSize;
            return this;
        }
        public PaginationSettingBuilder SetTransactionPage(int currentPage)
        {
            setting.CurrentPage = currentPage;
            return this;
        }
        public PaginationSettingBuilder SetTransactionType(SyncMode syncMode)
        {
            setting.SyncMode = syncMode;
            return this;
        }
        public PaginationSettingBuilder SetColumnList(string columnName)
        {
            setting.ColumnsName = columnName;
            return this;
        }
        public PaginationSetting Build()
        {
            return setting;
        }

    }
}
