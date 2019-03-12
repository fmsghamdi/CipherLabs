//using CL.ActiveEngine.Core.Configurations;
using CL.ActiveEngine.AD.Jobs.Workflows;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Timer used to sync from Database to Active Directory
/// </summary>
namespace CL.ActiveEngine.AD.Jobs.HostedServices
{
    internal class StudentHostedService : IHostedService, IDisposable
    {
        private readonly ILogger _logger;
        private Timer _timer;
        public IServiceProvider Services { get; }

        public StudentHostedService(ILogger<StudentHostedService> logger, IServiceProvider services)
        {
            _logger = logger;
            Services = services;
        }
        private async void DoWork(object state)
        {
            using (var scope = Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ActiveContext>();
                var wfLogger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>();
                StudentADWorkflow workflow = new StudentADWorkflow(context, wfLogger);
                SyncDriver driver = default(SyncDriver);
                if (driver is null)
                {
                    //Check the driver status
                    driver = context.SyncDrivers.Where(s => s.SyncStatus == SyncStatus.Configured || s.SyncStatus == SyncStatus.Completed)
                  .AsNoTracking().FirstOrDefault();
                    if (driver == null) //Check if there is runnin sync driver
                    {
                        driver = context.SyncDrivers.Where(s => s.SyncStatus == SyncStatus.Running).AsNoTracking().FirstOrDefault();
                        if (driver == null)
                            return;
                    }
                    await workflow.StartProcessingAsync(driver);
                }

            }
            _logger.LogInformation("Timed Background Service is Finished.");
        }
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Timed Background Service is starting.");

            _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromMinutes(10));

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Timed Background Service is stopping.");

            _timer?.Change(Timeout.Infinite, 0);

            return Task.CompletedTask;
        }
        public void Dispose()
        {
            _timer.Dispose();
        }
    }
}
