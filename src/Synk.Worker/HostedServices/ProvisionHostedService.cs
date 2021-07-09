using CL.ActiveEngine.AD.Jobs.Queues;
using CL.ActiveEngine.Core.Connectors;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Workflow.ADSync;
using CL.ActiveEngine.Workflow.ADSync.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Synk.Identity.Management.Automation;
using System;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Timer used to sync from Database to Active Directory
/// </summary>
namespace CL.ActiveEngine.AD.Jobs.HostedServices
{
    internal class ProvisionHostedService : IHostedService, IDisposable
    {
      
        private Timer _timer;
        private readonly ILogger _logger;
        public IServiceProvider Services { get; }

        public ProvisionHostedService(IServiceProvider services,ILogger<ProvisionHostedService> logger)
        {
                  
            Services = services;
            _logger = logger;
        }
        private async void DoWork(object state)
        {
            using (var scope = Services.CreateScope())
            {                  
                //var context = scope.ServiceProvider.GetRequiredService<ActiveContext>();
                ////Get service from service collection
                //var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();
                //var apiReader = scope.ServiceProvider.GetRequiredService<IApiReaderService>();
                ////Get the Queue service
                //var queueService = scope.ServiceProvider.GetRequiredService<IBackgroundTaskQueue>();
                //var factory = scope.ServiceProvider.GetRequiredService<IServiceScopeFactory>();
                var workflow = scope.ServiceProvider.GetRequiredService<UserProvisioning>();// new DbUserWF(context,taskService,queueService,Services,apiReader);
                await workflow.StartProcessingAsync();
                //Start timer      
                _timer.Change(TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(10));
                _logger.LogInformation("Sync Finshed at {Time}", DateTime.Now);
            }
        }
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Sync Started At {Time}", DateTime.Now);
            _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromMinutes(10));
            _timer.Change(0, Timeout.Infinite);
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {        
            _timer?.Change(Timeout.Infinite, 0);            
            return Task.CompletedTask;
        }
        public void Dispose()
        {
            _timer.Dispose();
        }
    }
}
