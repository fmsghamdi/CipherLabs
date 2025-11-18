using Microsoft.EntityFrameworkCore;
using Synk.Domain.Config;

namespace CL.ActiveEngine.Core.Data;

public class SynkConfigDbContext : DbContext
{
    public SynkConfigDbContext(DbContextOptions<SynkConfigDbContext> options) : base(options) {}

    public DbSet<AdConnection> AdConnections => Set<AdConnection>();
    public DbSet<OuMapping> OuMappings => Set<OuMapping>();
    public DbSet<SyncJob> SyncJobs => Set<SyncJob>();
    public DbSet<SyncJobDetail> SyncJobDetails => Set<SyncJobDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AdConnection>(b =>
        {
            b.ToTable("AdConnections");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).UseIdentityColumn();
            b.Property(x => x.Name).HasColumnType("nvarchar(100)").IsRequired();
            b.Property(x => x.DomainName).HasColumnType("nvarchar(200)").IsRequired();
            b.Property(x => x.LdapPath).HasColumnType("nvarchar(300)").IsRequired();
            b.Property(x => x.Username).HasColumnType("nvarchar(200)");
            b.Property(x => x.PasswordSecret).HasColumnType("nvarchar(200)");
            b.Property(x => x.UseSsl).HasColumnType("bit").HasDefaultValue(false);
            b.Property(x => x.CreatedAt).HasColumnType("datetime2").HasDefaultValueSql("SYSDATETIME()");
            b.Property(x => x.IsActive).HasColumnType("bit").HasDefaultValue(true);
        });

        modelBuilder.Entity<OuMapping>(b =>
        {
            b.ToTable("OuMappings");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).UseIdentityColumn();
            b.Property(x => x.EmployeeTypeId).IsRequired();
            b.Property(x => x.GenderId);
            b.Property(x => x.DepartmentPattern).HasColumnType("nvarchar(200)");
            b.Property(x => x.TargetOuDn).HasColumnType("nvarchar(512)").IsRequired();
            b.Property(x => x.IsEnabled).HasColumnType("bit").HasDefaultValue(true);
            b.Property(x => x.CreatedAt).HasColumnType("datetime2").HasDefaultValueSql("SYSDATETIME()");
        });

        modelBuilder.Entity<SyncJob>(b =>
        {
            b.ToTable("SyncJobs");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).UseIdentityColumn();
            b.Property(x => x.StartedAt).HasColumnType("datetime2").HasDefaultValueSql("SYSDATETIME()");
            b.Property(x => x.FinishedAt).HasColumnType("datetime2");
            b.Property(x => x.Status).HasColumnType("nvarchar(50)").HasDefaultValue("Running").IsRequired();
            b.Property(x => x.TotalPersons);
            b.Property(x => x.CreatedCount);
            b.Property(x => x.UpdatedCount);
            b.Property(x => x.DisabledCount);
            b.Property(x => x.ErrorCount);
            b.Property(x => x.LogSummary).HasColumnType("nvarchar(max)");

            b.HasMany(x => x.Details)
             .WithOne(d => d.SyncJob)
             .HasForeignKey(d => d.SyncJobId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SyncJobDetail>(b =>
        {
            b.ToTable("SyncJobDetails");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).UseIdentityColumn();
            b.Property(x => x.SyncJobId).IsRequired();
            b.Property(x => x.PersonId).IsRequired(); // logical FK only (cross-database)
            b.Property(x => x.ActionTaken).HasColumnType("nvarchar(50)").IsRequired();
            b.Property(x => x.Message).HasColumnType("nvarchar(max)");
            b.Property(x => x.CreatedAt).HasColumnType("datetime2").HasDefaultValueSql("SYSDATETIME()");
        });
    }
}
