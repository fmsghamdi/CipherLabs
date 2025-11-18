using System.Collections.Generic;

namespace Synk.Domain.University;

public class Person
{
    public int Id { get; set; }
    public long EmployeeID { get; set; }
    public long? EmployeeNumber { get; set; }
    public long? NationalID { get; set; }
    public string GivenName { get; set; } = null!;
    public string? MiddleName { get; set; }
    public string FamilyName { get; set; } = null!;
    public string DisplayName { get; set; } = null!;

    public int GenderId { get; set; }
    public int EmployeeTypeId { get; set; }

    public string? Company { get; set; }
    public string? Department { get; set; }
    public string? JobTitle { get; set; }
    public string? Email { get; set; }
    public string? Mobile { get; set; }
    public string Status { get; set; } = null!;

    // Navigation
    public Gender Gender { get; set; } = null!;
    public EmployeeType EmployeeType { get; set; } = null!;
    public ICollection<AdAccount> AdAccounts { get; set; } = new List<AdAccount>();
}
