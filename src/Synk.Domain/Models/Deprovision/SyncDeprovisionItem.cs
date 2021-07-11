using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Deprovision
{
    public class SyncDeprovisionItem
    {
        [Key]
        public  string ItemID { get; set; }
        public bool UserRemoved { get; set; }
        public bool LicenseRemoved { get; set; }
        public bool GroupRemoved { get; set; }
        public DateTime CratedAt { get; set; }
        public DateTime ModifiedAt { get; set; }
        public int NoOfTry { get; set; }
        public string Message { get; set; }

        #region ForeignKey
        [ForeignKey("SyncDeprovision")]
        public int SyncDeprovisionID { get; set; }
        public SyncDeprovision SyncDeprovision { get; set; }
        #endregion
    }
}
