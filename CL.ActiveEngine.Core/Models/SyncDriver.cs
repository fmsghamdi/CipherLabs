using System;
using System.ComponentModel.DataAnnotations;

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
        #region OptionalData

        public DateTime? LastRun { get; set; }
        public string PKName { get; set; }
        public string OrderByName { get; set; }
        public string UpdateChekerName { get; set; }
        public SchedulingOption Scheduling { get; set; }
        public string OUName { get; set; }
        public string RunAt { get; set; }
        public PaswordTypeOption PasswordType { get; set; }
        public string PasswordFixedValue { get; set; }
        public string PasswordSuffix { get; set; }
        public string PasswordSuffixValue { get; set; }
        public string EmailPrefix { get; set; }
        public string EmailColumn { get; set; }
        public string EmailDomain { get; set; }
        #endregion
    }
}
