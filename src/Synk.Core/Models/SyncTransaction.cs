using System;

/// <summary>
/// Hanlde the Transaction of Sync
/// </summary>
namespace CL.ActiveEngine.Core.Models
{
    public class SyncTransaction
    {
        public int SyncTransactionID { get; set; }    
        public DateTime? SyncStarted { get; set; }
        public DateTime? SyncFinished { get; set; }    
        public SyncMode SyncMode { get; set; }
        public bool? SyncInstant { get; set; } = false;
        public int CurrentPage { get; set; }
        #region PK
        public int SyncDriverID { get; set; }
        public SyncDriver SyncDriver { get; set; }
        #endregion
    }
}
