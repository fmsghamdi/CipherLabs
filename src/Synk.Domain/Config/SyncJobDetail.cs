using System;

namespace Synk.Domain.Config;

public class SyncJobDetail
{
    public int Id { get; set; }
    public int SyncJobId { get; set; }
    public int PersonId { get; set; } // logical FK to UniversitySourceDb.dbo.Persons.Id (cross-db)
    public string ActionTaken { get; set; } = null!; // Created / Updated / Disabled / Skipped / Error / Simulated
    public string? Message { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public SyncJob SyncJob { get; set; } = null!;
}
