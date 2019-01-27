using CL.ActiveEngine.Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace CL.ActiveEngine.Core.Extensions
{
    public static class EngineContextExtension
    {
        public static void AddActiveEngineContext(this IServiceCollection services, Action<DbContextOptionsBuilder> options)
        {
            services.AddDbContext<ActiveContext>(options);
            
        }
}
}
