using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CL.ActiveEngine.Core.Models
{
    public class SyncEvent
    {
        public int SyncEventID { get; set; }
       
        public string EventName { get; set; }
        public string EventDiscription { get; set; }
        public bool Activate { get; set; }
        public string EventPath { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        #region ForeignKey
        [ForeignKey("SyncTransaction")]
        public int? SyncTransactionID { get; set; }
        public SyncTransaction SyncTransaction { get; set; }
        #endregion
    }
}
