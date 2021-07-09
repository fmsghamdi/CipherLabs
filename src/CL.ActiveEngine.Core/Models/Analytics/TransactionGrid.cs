using CL.ActiveEngine.Core.Data.Automation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Analytics
{
    public class TransactionGrid
    {
        public int SyncLogID { get; set; }
        public string ItemID { get; set; }
        public string Message { get; set; }
        public string Data { get; set; }
        public string Exception { get; set; }
        public DateTime CreateAt { get; set; }
        public ActionTypeOption ActionType { get; set; }       
        public int SyncTransactionID { get; set; }
        public int SyncDriverID { get; set; }
        public string SyncName { get; set; }
    }
}
