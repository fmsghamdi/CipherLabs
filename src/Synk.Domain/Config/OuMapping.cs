using System;

namespace Synk.Domain.Config;

public class OuMapping
{
    public int Id { get; set; }
    public int EmployeeTypeId { get; set; }
    public int? GenderId { get; set; }
    public string? DepartmentPattern { get; set; }
    public string TargetOuDn { get; set; } = null!;
    public bool IsEnabled { get; set; }
    public DateTime CreatedAt { get; set; }
}
