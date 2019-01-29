using Microsoft.Extensions.Configuration;
using System;

namespace CL.ActiveEngine.Core.Configurations
{
    public class DefaultConfigurationBuilder
    {

        public static IConfigurationBuilder Default()
        {
            ConfigurationBuilder configurationBuilder = new ConfigurationBuilder();
            return configurationBuilder
                  .SetBasePath(AppContext.BaseDirectory)
                  .AddJsonFile("appsettings.json");

        }
    }
}
