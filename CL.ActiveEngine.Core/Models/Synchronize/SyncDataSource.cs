using System.ComponentModel.DataAnnotations;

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

        [Required(ErrorMessage = "Set table name")]
        [Display(Name = "")]
        public string TableName { get; set; }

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
       
    }
}
