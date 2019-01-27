using CL.ActiveEngine.Core.Factory;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models
{
    public class SyncDriver
    {
        [Key]
        public int SyncDriverID { get; set; }
        public DbType DbType { get; set; }
        public string SyncName { get; set; }
        public string SyncDescription { get; set; }
        public string ServerName { get; set; }
        public string DatabaseName { get; set; }
        public short? IntegratedSecurity { get; set; }
        public string UserName { get; set; }
        public string TnsConnection { get; set; }
        public string TableName { get; set; }
        public SyncStatus SyncStatus { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        #region OptionalDate
     
        public DateTime? LastRun { get; set; }
        public string PKName { get; set; }      
        public string OrderByName { get; set; }     
        public SchedulingOption Scheduling { get; set; }      
        public string OUName { get; set; }      
        public string RunAt { get; set; }      
        public PaswordTypeOption PasswordType { get; set; }       
        public string PasswordFixedValue { get; set; }      
        public string PasswordSuffix { get; set; }      
        public string PasswordSuffixValue { get; set; }
        #endregion
    }
}
