using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Deprovision
{
    public class SyncDeprovision
    {
        public int SyncDeprovisionID { get; set; }
        public int DeleteAfter { get; set; }
        public bool RemoveLicense { get; set; }
        public bool RemoveGroup { get; set; }
        public string LicenseList { get; set; }
        public string GroupList { get; set; }

        public int SyncDriverID { get; set; }
        public SyncDriver SyncDriver { get; set; }

    }
}
