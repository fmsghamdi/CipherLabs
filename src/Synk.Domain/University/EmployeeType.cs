using System.Collections.Generic;

namespace Synk.Domain.University;

public class EmployeeType
{
    public int Id { get; set; } // 1..5
    public string NameAr { get; set; } = null!;
    public string NameEn { get; set; } = null!;
    public bool IsAcademic { get; set; }
    public bool IsEmployee { get; set; }
    public bool IsStudent { get; set; }

    // Navigation
    public ICollection<Person> Persons { get; set; } = new List<Person>();
}
