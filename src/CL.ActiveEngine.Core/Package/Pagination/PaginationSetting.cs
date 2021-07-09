using CL.ActiveEngine.Core.Models;
using System;

namespace CL.ActiveEngine.Core.Package.Pagination
{
    public class PaginationSetting
    {

        public string PkName { get; set; }
        public string ColumnsName { get; set; }
        public string PasswordSuffixName { get; set; }
        public string TableName { get; set; }
        public string OrderByName { get; set; }
        public string UpdateByName { get; set; }
        public DateTime? LastRun { get; set; }
        public DateTime? ToRun { get; set; }
        public int CurrentPage { get; set; }
        public int pageSize { get; set; }
        public SyncMode SyncMode { get; set; }
        public DbType DriverType { get; set; }
    }
}
