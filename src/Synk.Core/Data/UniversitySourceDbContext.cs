using Microsoft.EntityFrameworkCore;
using Synk.Domain.University;

namespace CL.ActiveEngine.Core.Data;

public class UniversitySourceDbContext : DbContext
{
    public UniversitySourceDbContext(DbContextOptions<UniversitySourceDbContext> options) : base(options) {}

    public DbSet<Person> Persons => Set<Person>();
    public DbSet<Gender> Genders => Set<Gender>();
    public DbSet<EmployeeType> EmployeeTypes => Set<EmployeeType>();
    public DbSet<AdAccount> AdAccounts => Set<AdAccount>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Persons
        modelBuilder.Entity<Person>(b =>
        {
            b.ToTable("Persons");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).UseIdentityColumn();
            b.Property(x => x.EmployeeID).HasColumnType("bigint").IsRequired();
            b.Property(x => x.EmployeeNumber).HasColumnType("bigint");
            b.Property(x => x.NationalID).HasColumnType("bigint");
            b.Property(x => x.GivenName).HasColumnType("nvarchar(100)").IsRequired();
            b.Property(x => x.MiddleName).HasColumnType("nvarchar(100)");
            b.Property(x => x.FamilyName).HasColumnType("nvarchar(100)").IsRequired();
            b.Property(x => x.DisplayName).HasColumnType("nvarchar(200)").IsRequired();
            b.Property(x => x.GenderId).HasColumnName("Gender").IsRequired();
            b.Property(x => x.EmployeeTypeId).HasColumnName("EmployeeType").IsRequired();
            b.Property(x => x.Company).HasColumnType("nvarchar(200)");
            b.Property(x => x.Department).HasColumnType("nvarchar(200)");
            b.Property(x => x.JobTitle).HasColumnType("nvarchar(200)");
            b.Property(x => x.Email).HasColumnType("nvarchar(200)");
            b.Property(x => x.Mobile).HasColumnType("nvarchar(50)");
            b.Property(x => x.Status).HasColumnType("nvarchar(50)").IsRequired();

            b.HasOne(x => x.Gender)
             .WithMany(x => x.Persons)
             .HasForeignKey(x => x.GenderId);

            b.HasOne(x => x.EmployeeType)
             .WithMany(x => x.Persons)
             .HasForeignKey(x => x.EmployeeTypeId);
        });

        // Genders
        modelBuilder.Entity<Gender>(b =>
        {
            b.ToTable("Genders");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedNever();
            b.Property(x => x.NameAr).HasColumnType("nvarchar(50)").IsRequired();
            b.Property(x => x.NameEn).HasColumnType("nvarchar(50)").IsRequired();
        });

        // EmployeeTypes
        modelBuilder.Entity<EmployeeType>(b =>
        {
            b.ToTable("EmployeeTypes");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedNever();
            b.Property(x => x.NameAr).HasColumnType("nvarchar(100)").IsRequired();
            b.Property(x => x.NameEn).HasColumnType("nvarchar(100)").IsRequired();
            b.Property(x => x.IsAcademic).HasColumnType("bit").HasDefaultValue(false);
            b.Property(x => x.IsEmployee).HasColumnType("bit").HasDefaultValue(false);
            b.Property(x => x.IsStudent).HasColumnType("bit").HasDefaultValue(false);
        });

        // AdAccounts
        modelBuilder.Entity<AdAccount>(b =>
        {
            b.ToTable("AdAccounts");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).UseIdentityColumn();
            b.Property(x => x.PersonId).IsRequired();
            b.Property(x => x.SamAccountName).HasColumnType("nvarchar(100)").IsRequired();
            b.Property(x => x.UserPrincipalName).HasColumnType("nvarchar(256)").IsRequired();
            b.Property(x => x.DistinguishedName).HasColumnType("nvarchar(512)").IsRequired();
            b.Property(x => x.ObjectGuid).HasColumnType("uniqueidentifier");
            b.Property(x => x.Email).HasColumnType("nvarchar(256)");
            b.Property(x => x.ProxyAddresses).HasColumnType("nvarchar(max)");
            b.Property(x => x.IsEnabled).HasColumnType("bit").HasDefaultValue(true);
            b.Property(x => x.LastSyncedAt).HasColumnType("datetime2");
            b.Property(x => x.CreatedAt).HasColumnType("datetime2").HasDefaultValueSql("SYSDATETIME()");

            b.HasOne(x => x.Person)
             .WithMany(x => x.AdAccounts)
             .HasForeignKey(x => x.PersonId);
        });
    }
}
