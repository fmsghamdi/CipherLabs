using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Logger;
using CL.Timers.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using System;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace CL.ActiveEngine.AD.Jobs.HostedServices
{
    public class TimersHostedService : IHostedService, IDisposable
    {
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;
        private Timer _timer;
        public IServiceProvider Services { get; }

        public TimersHostedService(IServiceProvider services, IConfiguration configuration)
        {

            Services = services;
            _configuration = configuration;
            _logger = LoggerFactory.CreateDbLogger(new LoggerSetting(
                configuration.GetConnectionString("DefaultConnection"), LogSourceOptions.TimerLog));
        }
        private async void DoWork(object state)
        {
            //Use Looger 

            using (var scope = Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ActiveContext>();
                //Load synctimer
                var timerList = await context.SyncTimers.Select(t => new { t.TimerPath, t.AssemblyName, t.TimerName }).ToListAsync();
                //Start timer
                //Load Througn assembly list
                TimerProperties properties = new TimerProperties("", _logger);
                foreach (var timer in timerList)
                {
                    _logger.Information("The Timer {Timer} start at {Time}", timer.TimerName, DateTime.Now);
                    var assembly = Assembly.LoadFrom(timer.TimerPath + "\\" + timer.AssemblyName + ".dll");
                    foreach (var type in assembly.DefinedTypes)
                    {
                        if (type.BaseType.Name == ("BaseTimer"))
                        {
                            var method = type.GetMethod("Execute");
                            var obj = Activator.CreateInstance(type);
                            method.Invoke(obj, new[] { properties });
                        }
                    }
                    _logger.Information("The Timer {Timer} finshied at {Time}", timer.TimerName, DateTime.Now);
                }
                //_logger.LogInformation("Finished the work");
                _timer.Change(TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(10));

            }
            _logger.Information("All Timer Finished at {Timd}",DateTime.Now);
        }
        public Task StartAsync(CancellationToken cancellationToken)
        {
            //_logger.LogInformation("Timed Background Service is starting.");
            _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromMinutes(10));
            _timer.Change(0, Timeout.Infinite);//stop timer
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            //_logger.LogInformation("Timed Background Service is stopping.");

            _timer?.Change(Timeout.Infinite, 0);

            return Task.CompletedTask;
        }
        public void Dispose()
        {
            _timer.Dispose();
        }
    }
}
