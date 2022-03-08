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
        public string NameSpace { get; set; }
        #region ForeignKey

        [ForeignKey("SyncDriverIDs")]
        public int SyncDriverID { get; set; }
        public SyncDriver SyncDriver { get; set; }
        #endregion
    }
}
