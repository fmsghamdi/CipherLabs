using System.Collections.Generic;

namespace Synk.Domain.University;

public class Gender
{
    public int Id { get; set; } // 1 = Male, 2 = Female
    public string NameAr { get; set; } = null!;
    public string NameEn { get; set; } = null!;

    // Navigation
    public ICollection<Person> Persons { get; set; } = new List<Person>();
}
