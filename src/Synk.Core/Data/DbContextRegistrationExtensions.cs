using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CL.ActiveEngine.Core.Data;

public static class DbContextRegistrationExtensions
{
    public static IServiceCollection AddUniversitySourceDb(this IServiceCollection services, string? connectionString)
    {
        services.AddDbContext<UniversitySourceDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sql =>
            {
                sql.EnableRetryOnFailure();
            });
        });
        return services;
    }

    public static IServiceCollection AddSynkConfigDb(this IServiceCollection services, string? connectionString)
    {
        services.AddDbContext<SynkConfigDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sql =>
            {
                sql.EnableRetryOnFailure();
            });
        });
        return services;
    }
}
