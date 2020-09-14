using CL.ActiveEngine.Core.Models.Pipeline;
using CL.ActiveEngine.Core.Models.Synchronize;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CL.ActiveEngine.Core.Models
{
    public class SyncDriver
    {
        [Key]
        public int SyncDriverID { get; set; }
        public DbType DbType { get; set; }
        public string SyncName { get; set; }
        public string SyncDescription { get; set; }
        //public string ServerName { get; set; }
        //public string DatabaseName { get; set; }
        //public short? IntegratedSecurity { get; set; }
        //public string UserName { get; set; }
        //public string TnsConnection { get; set; }
        public string TableName { get; set; }
        public SyncStatus SyncStatus { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public ConstraintOption? ConstraintOption { get; set; }
        public SyncType? SyncType { get; set; }
        #region Office365
        //public string ClientID { get; set; }
        //public string TenantID { get; set; }
        //public string ClientSecret { get; set; }
        #endregion
        #region ForeignKey
        [ForeignKey("SyncDataSource")]
        public int? DataSourceID { get; set; }
        public SyncDataSource SyncDataSource { get; set; }
        #endregion

        #region OptionalData

        public DateTime? LastRun { get; set; }
        public DateTime? ToRun { get; set; }
        public string PKName { get; set; }
        public string OrderByName { get; set; }
        public string UpdateChekerName { get; set; }
        public SchedulingOption Scheduling { get; set; }
        public string OUName { get; set; }
        public DateTime? RunAt { get; set; }
        public PaswordTypeOption PasswordType { get; set; }
        public string PasswordFixedValue { get; set; }
        public string PasswordSuffix { get; set; }
        public string PasswordSuffixValue { get; set; }
        #endregion
        #region Collections
        public ICollection<PipelineDefinition> PipelineDefinitions { get; set; }
        public ICollection<ColumnAttributeMapping> ColumnAttributeMappings { get; set; }
        #endregion
    }
}
