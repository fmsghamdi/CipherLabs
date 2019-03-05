using System;

/// <summary>
/// Hanlde the Transaction of Sync
/// </summary>
namespace CL.ActiveEngine.Core.Models
{
    public class SyncTransaction
    {
        public int SyncTransactionID { get; set; }
        public int TotalCounts { get; set; }
        public int SuccessSync { get; set; }
        public int FailedSync { get; set; }
        public  int NewSync { get; set; }
        public int UpdateSync { get; set; }
        public DateTime SyncStarted { get; set; }
        public DateTime? SyncFinished { get; set; }    
        public SyncMode SyncMode { get; set; }
        public int CurrentPage { get; set; }
        #region PK
        public int SyncDriverID { get; set; }
        #endregion
    }
}
