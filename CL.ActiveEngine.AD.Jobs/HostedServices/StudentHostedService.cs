//using CL.ActiveEngine.Core.Configurations;
using CL.ActiveEngine.AD.Jobs.Workflows;
using CL.ActiveEngine.Core.Data;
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
                //Stop timer
              
                var context = scope.ServiceProvider.GetRequiredService<ActiveContext>();
                var wfLogger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>();
                StudentADWorkflow workflow = new StudentADWorkflow(context, wfLogger);
                await workflow.StartProcessingAsync();
                //Start timer
                _logger.LogInformation("Finished the work");
                _timer.Change(TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(10));

            }
            _logger.LogInformation("Timed Background Service is Finished.");
        }
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Timed Background Service is starting.");

            _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromMinutes(10));
            _timer.Change(0, Timeout.Infinite);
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
