using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Logger;
using CL.ActiveEngine.Workflow.ADSync;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Timer used to sync from Database to Active Directory
/// </summary>
namespace CL.ActiveEngine.AD.Jobs.HostedServices
{
    internal class UserHostedService : IHostedService, IDisposable
    {
        private readonly Serilog.ILogger _logger;
        private readonly IConfiguration _configuration;
        private Timer _timer;
        public IServiceProvider Services { get; }

        public UserHostedService(IServiceProvider services,IConfiguration configuration)
        {
            _configuration = configuration;
            _logger = Logger.LoggerFactory.CreateDbLogger(new LoggerSetting(
                configuration.GetConnectionString("DefaultConnection"),LogSourceOptions.SyncLog));
            Services = services;
        }
        private async void DoWork(object state)
        {
            using (var scope = Services.CreateScope())
            {
               
                _logger.Information("Starting the sync at {Time}", DateTime.Now);
                var context = scope.ServiceProvider.GetRequiredService<ActiveContext>();
                DbUserWF workflow = new DbUserWF(context, _logger);
                await workflow.StartProcessingAsync();
                //Start timer      
                _timer.Change(TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(10));
                _logger.Information("Sync Finished At {Time}", DateTime.Now);

            }
        }
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromMinutes(10));
            _timer.Change(0, Timeout.Infinite);
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.Information("Sync stopped at {Time}", DateTime.Now);
            _timer?.Change(Timeout.Infinite, 0);            
            return Task.CompletedTask;
        }
        public void Dispose()
        {
            _timer.Dispose();
        }
    }
}
