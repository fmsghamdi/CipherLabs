using CL.ActiveEngine.Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Microsoft.Extensions.DependencyInjection
{
    /// <summary>
    /// Active Engine Db Context
    /// </summary>
    public static class EngineContextExtension
    {
        public static void AddActiveEngineContext(this IServiceCollection services,string connectionString)
        {
            services.AddDbContext<ActiveContext>(options=>options.UseSqlServer(connectionString));
            
        }
}
}
