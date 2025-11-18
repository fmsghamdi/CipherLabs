using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Synk.Domain.Config;
using Synk.Domain.University;

namespace CL.ActiveEngine.AD.Jobs.Services;

public class SyncRunner : ISyncRunner
{
    private readonly UniversitySourceDbContext _source;
    private readonly SynkConfigDbContext _config;
    private readonly ILogger<SyncRunner> _logger;
    private readonly IConfiguration _configuration;

    public SyncRunner(UniversitySourceDbContext source, SynkConfigDbContext config, ILogger<SyncRunner> logger, IConfiguration configuration)
    {
        _source = source;
        _config = config;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task RunOnceAsync(CancellationToken cancellationToken = default)
    {
        var batchSize = _configuration.GetValue<int?>("Sync:BatchSize") ?? 500;
        _logger.LogInformation("Starting sync job with batch size {Batch}", batchSize);

        // Ensure connections (simple health check)
        await _source.Database.OpenConnectionAsync(cancellationToken);
        await _source.Database.CloseConnectionAsync();
        await _config.Database.OpenConnectionAsync(cancellationToken);
        await _config.Database.CloseConnectionAsync();

        var job = new SyncJob
        {
            Status = "Running",
            StartedAt = DateTime.UtcNow
        };
        await _config.SyncJobs.AddAsync(job, cancellationToken);
        await _config.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Created SyncJob with Id {JobId}", job.Id);

        // Base query for active persons
        var activePersonsQuery = _source.Persons.AsNoTracking().Where(p => p.Status == "Active");
        var totalActive = await activePersonsQuery.CountAsync(cancellationToken);
        _logger.LogInformation("Total active persons to process: {Total}", totalActive);

        // Keyset pagination by Id to avoid large Skip/Take offsets
        int lastId = 0;
        int processed = 0;
        while (true)
        {
            var batch = await activePersonsQuery
                .Where(p => p.Id > lastId)
                .OrderBy(p => p.Id)
                .Take(batchSize)
                .Select(p => new
                {
                    p.Id,
                    p.EmployeeID,
                    p.EmployeeTypeId,
                    p.GenderId,
                    p.Email,
                    p.Department
                })
                .ToListAsync(cancellationToken);

            if (batch.Count == 0)
                break;

            // Load configuration once per batch
            var mappings = await _config.OuMappings.AsNoTracking().Where(x => x.IsEnabled).ToListAsync(cancellationToken);
            var adConn = await _config.AdConnections.AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.Id).FirstOrDefaultAsync(cancellationToken);

            string ConnName() => adConn != null ? adConn.Name : "NO_AD_CONNECTION";

            var details = new List<SyncJobDetail>(batch.Count);
            foreach (var p in batch)
            {
                // Match mapping: EmployeeTypeId required, GenderId optional, DepartmentPattern optional (contains)
                var candidates = mappings.Where(m => m.EmployeeTypeId == p.EmployeeTypeId && (!m.GenderId.HasValue || m.GenderId.Value == p.GenderId));
                if (!string.IsNullOrEmpty(p.Department))
                {
                    candidates = candidates.Where(m => string.IsNullOrEmpty(m.DepartmentPattern) || p.Department.IndexOf(m.DepartmentPattern, System.StringComparison.OrdinalIgnoreCase) >= 0);
                }
                else
                {
                    candidates = candidates.Where(m => string.IsNullOrEmpty(m.DepartmentPattern));
                }
                // Ranking by specificity: Gender specified + DepartmentPattern specified first
                var mapping = candidates
                    .OrderByDescending(m => m.GenderId.HasValue)
                    .ThenByDescending(m => !string.IsNullOrEmpty(m.DepartmentPattern))
                    .FirstOrDefault();

                var ouInfo = mapping != null ? mapping.TargetOuDn : "OuMapping=NOT_FOUND";
                var message = $"EmpID={p.EmployeeID}; EmpType={p.EmployeeTypeId}; Gender={p.GenderId}; Email={p.Email}; Dept={p.Department}; OuPath={ouInfo}; AdConn={ConnName()}";

                details.Add(new SyncJobDetail
                {
                    SyncJobId = job.Id,
                    PersonId = p.Id,
                    ActionTaken = "Simulated",
                    Message = message,
                    CreatedAt = DateTime.UtcNow
                });
                lastId = p.Id; // advance keyset
            }

            await _config.SyncJobDetails.AddRangeAsync(details, cancellationToken);
            await _config.SaveChangesAsync(cancellationToken);

            processed += batch.Count;
            _logger.LogInformation("Processed {Count} persons in this batch. Total processed so far: {Processed}", batch.Count, processed);
        }

        job.TotalPersons = totalActive;
        job.CreatedCount = 0;
        job.UpdatedCount = 0;
        job.DisabledCount = 0;
        job.ErrorCount = 0;
        job.Status = "Success";
        job.FinishedAt = DateTime.UtcNow;
        await _config.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Finished sync job. TotalActive={Total}, Processed={Processed}", totalActive, processed);
    }
}
