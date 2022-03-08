using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Deprovision
{
    public class SyncDeprovisionLog
    {
        [Key]
        public int LogID { get; set; }
        public string ItemID { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool UserRemoved { get; set; }
        public bool GroupRemoved { get; set; }
        public bool LicenseRemoved { get; set; }
        public string Message { get; set; }

        [ForeignKey("SyncDeprovision")]
        public int SyncDeprovisionID { get; set; }
        public SyncDeprovision SyncDeprovision { get; set; }


    }
}
