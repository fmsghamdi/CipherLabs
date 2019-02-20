using CL.ActiveEngine.Core.Models;
using System.ComponentModel.DataAnnotations;


namespace CL.ActiveEngine.Core.ViewModel
{/// <summary>
/// ViewModel For SyncDriver table
/// </summary>
    public class SyncDriverViewModel
    {
        public DbType DbType { get; set; }
        public string SyncName { get; set; }
        public string SyncDescription { get; set; }

        public string TableName { get; set; }
        #region  SQLServer
        public string ServerName { get; set; }
        public string DatabaseName { get; set; }
        public short? IntegratedSecurity { get; set; }
        public string SQLUserName { get; set; }
        [DataType(DataType.Password)]
        public string SQLPassword { get; set; }
        #endregion
        #region Oracle
        public string TnsConnection { get; set; }
        public string OracleUserName { get; set; }
        [DataType(DataType.Password)]
        public string OraclePassword { get; set; }
        #endregion
    }
}
