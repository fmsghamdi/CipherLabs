using System;

namespace Synk.Domain.Config;

public class AdConnection
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string DomainName { get; set; } = null!;
    public string LdapPath { get; set; } = null!;
    public string? Username { get; set; }
    // Note: store secret name/key reference, not the actual secret
    public string? PasswordSecret { get; set; }
    public bool UseSsl { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}
