using CL.ActiveEngine.Core.Models;
using System.ComponentModel.DataAnnotations;


namespace CL.ActiveEngine.Core.ViewModel
{/// <summary>
/// ViewModel For SyncDriver table
/// </summary>
    public class SyncDriverViewModel
    {
        public int SyncID { get; set; }
        [Required(ErrorMessage = "Seclect DataSource type")]
        [Display(Name = "DataSource Type")]
        public DbType DbType { get; set; }

        [Required(ErrorMessage = "Set DataSource name")]
        [Display(Name = "DataSource Name")]
        public string SyncName { get; set; }

        [Display(Name = "Description")]
        public string SyncDescription { get; set; }

        public string TableName { get; set; }
        #region  SQLServer

        [Required(ErrorMessage = "Set server name")]
        [Display(Name = "Server Name")]
        public string ServerName { get; set; }

        [Required(ErrorMessage = "Set Database name")]
        [Display(Name = "Database Name")]
        public string DatabaseName { get; set; }

        public short? IntegratedSecurity { get; set; }

        [Required(ErrorMessage = "Set User name")]
        [Display(Name = "User Name")]
        public string SQLUserName { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Set password")]
        [Display(Name = "Password")]
        public string SQLPassword { get; set; }
        #endregion

        #region Oracle
        [Required(ErrorMessage = "Set Tns connection")]
        [Display(Name = "Tns Name")]
        public string TnsConnection { get; set; }

        [Required(ErrorMessage = "Set user name")]
        [Display(Name = "User Name")]
        public string OracleUserName { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Set Password")]
        [Display(Name = "Password")]
        public string OraclePassword { get; set; }
        #endregion
        #region API
        [Required(ErrorMessage = "Set base address")]
        [Display(Name = "DataSource type")]
        public string BaseAddress { get; set; }
        public string AuthToken { get; set; }
        #endregion
    }
}
