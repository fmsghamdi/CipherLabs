using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CL.Entity.SyncAD
{
    public class OfficeItem
    {
        public string UPN { get; set; }
        public string[] OfficeGroups { get; set; }
        public string [] OfficeLicenses { get; set; }
    }
}
