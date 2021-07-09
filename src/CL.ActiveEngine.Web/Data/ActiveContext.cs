using CL.ActiveEngine.Web.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Web.Data
{
    public class ActiveContext: DbContext
    {
        public ActiveContext(DbContextOptions<ActiveContext> options) : base(options)
        {
        }
        public DbSet<SyncDriver> SyncDrivers { get; set; }
        public DbSet<ColumnAttributeMapping> ColumnAttributeMappings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SyncDriver>().ToTable("SyncDriver");
            modelBuilder.Entity<ColumnAttributeMapping>().ToTable("ColumnAttributeMapping");

        }
    }
}
