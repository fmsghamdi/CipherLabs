using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Workflow.ADSync.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CL.ActiveEngine.AD.Jobs.HostedServices
{
    public class ReceiverHostedService : IHostedService, IDisposable
    {

        private Timer _timer;
        private readonly ILogger _logger;
        public IServiceProvider Services { get; }
        public ReceiverHostedService(IServiceProvider services, ILogger<ReceiverHostedService> logger)
        {
            Services = services;
            _logger = logger;
        }
        private async void DoWork(object state)
        {
            using (var scope = Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ActiveContext>();
                //Get service from service collection
                var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();

                var queueReader = scope.ServiceProvider.GetRequiredService<IQueueService>();
                await queueReader.DeQueueItemAsync();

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
