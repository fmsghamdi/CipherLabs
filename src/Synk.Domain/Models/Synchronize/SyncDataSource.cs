using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;

namespace CL.ActiveEngine.Core.Models.Synchronize
{
    public class SyncDataSource
    {
        public int SyncDataSourceID { get; set; }

        [Required(ErrorMessage = "Set DataSource name")]
        [Display(Name = "DataSource Name")]
        public string DataSourceName { get; set; }

        [Display(Name ="Description")]
        public string Description { get; set; }
 
        public string UserName { get; set; }

        public string Password { get; set; }
        [Required(ErrorMessage = "Seclect DataSource type")]
        [Display(Name = "DataSource type")]
        public DbType DbType { get; set; }

        #region  SQLServer
        public string ServerName { get; set; }
        public string DatabaseName { get; set; }
        public short? IntegratedSecurity { get; set; }
        #endregion
        #region Oracle
  public string TnsConnection { get; set; }
        #endregion
        #region API
      
        public string BaseAddress { get; set; }
        public string SecureToken { get; set; }
        #endregion
        #region ForeignKey
        //[ForeignKey("SyncDriver")]
        //public int SyncDriverID { get; set; }
        //public SyncDriver SyncDriver { get; set; }
        #endregion
    }
}
