using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models
{
    public class SyncLog
    {
        public int SyncLogID { get; set; }
        public string Key { get; set; }
        public string Exception { get; set; }
        public DateTime CreateAt { get; set; }

        [ForeignKey("SyncDriver")]
        public int SyncDriverID { get; set; }
        public SyncDriver SyncDriver { get; set; }
    }
}
