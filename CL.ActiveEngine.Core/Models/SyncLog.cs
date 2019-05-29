using CL.ActiveEngine.Core.Data.Automation;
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
        public string ItemID { get; set; }
        public string Message { get; set; }
        public string Data { get; set; }
        public string Exception { get; set; }
        public DateTime CreateAt { get; set; }
        public ActionTypeOption ActionType { get; set; }
        [ForeignKey("SyncTransactionID")]
        public int SyncTransactionID { get; set; }
        public SyncTransaction SyncTransaction { get; set; }
    }
}
