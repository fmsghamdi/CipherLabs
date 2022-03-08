using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Analytics;
using CL.ActiveEngine.Core.Models.Deprovision;
using CL.ActiveEngine.Core.Models.Domain;
using CL.ActiveEngine.Core.Models.Pipeline;
using CL.ActiveEngine.Core.Models.Synchronize;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Data
{
    public class ActiveContext : DbContext
    {
        public ActiveContext(DbContextOptions<ActiveContext> options) : base(options)
        {
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.LogTo(Console.WriteLine);
       
        public DbSet<SyncDriver> SyncDrivers { get; set; }
        public DbSet<ColumnAttributeMapping> ColumnAttributeMappings { get; set; }
        public DbSet<SyncTransaction> SyncTransactions { get; set; }
        public DbSet<SyncEvent> SyncEvents { get; set; }
        public DbSet<SyncLog> SyncLogs { get; set; }
        public DbSet<SyncTimer> SyncTimers { get; set; }
        public DbSet<SyncDataSource> SyncDataSources { get; set; }
        public DbSet<DomainSetting> DomainSettings { get; set; }
        public DbSet<OfficeGraph> OfficeGraphs { get; set; }
        #region PipeLines
        public DbSet<PipelineTask> PipeLineTasks { get; set; }
        public DbSet<PipelineDefinition> PipelineDefinitions { get; set; }
        public DbSet<PipelineDefinitionDriver> PipelineDefinitionDrivers { get; set; }
        public DbSet<PipelineTaskOutput> PipelineTaskOutputs { get; set; }
        public DbSet<PipelineTaskQueue> PipelineTaskQueues { get; set; }
        #endregion
        #region Views
        public DbSet<TransactionSummary> TransactionSummaries { get; set; }
        #endregion
        #region Deprovision
        public DbSet<SyncDeprovision> SyncDeprovisions { get; set; }
        public DbSet<SyncDeprovisionItem> SyncDeprovisionItems { get; set; }
        public DbSet<SyncDeprovisionLog> SyncDeprovisionLogs { get; set; }
        #endregion
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SyncDriver>().ToTable("SyncDriver");
            modelBuilder.Entity<SyncEvent>().ToTable("SyncEvent");
            modelBuilder.Entity<ColumnAttributeMapping>().ToTable("ColumnAttributeMapping");
            modelBuilder.Entity<SyncTransaction>().ToTable("SyncTransaction");
            modelBuilder.Entity<SyncTimer>().ToTable("SyncTimer");
            modelBuilder.Entity<SyncDataSource>().ToTable("SyncDataSource");
            modelBuilder.Entity<PipelineTask>().ToTable(nameof(PipelineTask));
            modelBuilder.Entity<PipelineDefinition>().ToTable(nameof(PipelineDefinition));
            modelBuilder.Entity<PipelineTaskOutput>().ToTable(nameof(PipelineTaskOutput));
            modelBuilder.Entity<PipelineTaskQueue>().ToTable(nameof(PipelineTaskQueue));
            modelBuilder.Entity<OfficeGraph>().ToTable(nameof(OfficeGraph));
            modelBuilder.Entity<SyncDeprovision>().ToTable(nameof(SyncDeprovision));
            modelBuilder.Entity<SyncDeprovisionItem>().ToTable(nameof(SyncDeprovisionItem));

            //Include the Database Views
            modelBuilder.Entity<TransactionSummary>(option =>
            {
                option.HasNoKey();
                option.ToView("WeeklySummaryView");
            });
        }
    }
}
