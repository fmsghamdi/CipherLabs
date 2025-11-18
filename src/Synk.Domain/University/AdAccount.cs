using System;

namespace Synk.Domain.University;

public class AdAccount
{
    public int Id { get; set; }
    public int PersonId { get; set; }
    public string SamAccountName { get; set; } = null!;
    public string UserPrincipalName { get; set; } = null!;
    public string DistinguishedName { get; set; } = null!;
    public Guid? ObjectGuid { get; set; }
    public string? Email { get; set; }
    public string? ProxyAddresses { get; set; }
    public bool IsEnabled { get; set; }
    public DateTime? LastSyncedAt { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Person Person { get; set; } = null!;
}
