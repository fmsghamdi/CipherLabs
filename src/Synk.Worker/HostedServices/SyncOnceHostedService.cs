using CL.ActiveEngine.AD.Jobs.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CL.ActiveEngine.AD.Jobs.HostedServices;

public class SyncOnceHostedService : IHostedService
{
    private readonly ILogger<SyncOnceHostedService> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IHostApplicationLifetime _appLifetime; // modern host lifetime (avoid ambiguity)

    public SyncOnceHostedService(ILogger<SyncOnceHostedService> logger, IServiceScopeFactory scopeFactory, IHostApplicationLifetime appLifetime)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _appLifetime = appLifetime;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("SyncOnceHostedService starting");
        try
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var runner = scope.ServiceProvider.GetRequiredService<ISyncRunner>();
                await runner.RunOnceAsync(cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while running sync once hosted service");
        }
        finally
        {
            // stop the host after single run
            _appLifetime.StopApplication();
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("SyncOnceHostedService stopped");
        return Task.CompletedTask;
    }
}
