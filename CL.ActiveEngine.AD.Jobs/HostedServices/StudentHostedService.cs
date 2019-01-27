using CL.ActiveEngine.Core.Data;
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
        private ActiveContext _context;
        public IServiceProvider Services { get; }

        public StudentHostedService(ILogger<StudentHostedService> logger, ActiveContext context, IServiceProvider services)
        {
            _logger = logger;
            Services = services;
            _context = context;

        }
        private void DoWork(object state)
        {

            _logger.LogInformation("Timed Background Service is working.");
        }
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Timed Background Service is starting.");

            _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromMinutes(1));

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
