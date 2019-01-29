using CL.ActiveEngine.Core.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CL.ActiveEngine.Core.Data
{

    public class ContextFactory : IDesignTimeDbContextFactory<ActiveContext>
    {
        //public ContextFactory CreateDbContext(string[] args)
        //{
        //    var contextBuilder = new DbContextOptionsBuilder<ActiveContext>();

        //    var configuration = DefaultConfigurationBuilder.CreateDefault().Build();
        //    contextBuilder.UseSqlServer(configuration.GetConnectionString(Settings.ConnectionString));
        //    return new ContextFactory(contextBuilder.Options);
        //}

        public ActiveContext CreateDbContext(string[] args)
        {
            var contextBuilder = new DbContextOptionsBuilder<ActiveContext>();

            var configuration = DefaultConfigurationBuilder.Default().Build();
            contextBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            return new ActiveContext(contextBuilder.Options);
        }
    }

}
