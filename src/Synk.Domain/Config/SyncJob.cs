using System;
using System.Collections.Generic;

namespace Synk.Domain.Config;

public class SyncJob
{
    public int Id { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public string Status { get; set; } = null!; // Running / Success / Failed / Partial
    public int? TotalPersons { get; set; }
    public int? CreatedCount { get; set; }
    public int? UpdatedCount { get; set; }
    public int? DisabledCount { get; set; }
    public int? ErrorCount { get; set; }
    public string? LogSummary { get; set; }

    // Navigation
    public ICollection<SyncJobDetail> Details { get; set; } = new List<SyncJobDetail>();
}
