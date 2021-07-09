using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Pipeline
{
    public class PipelineTaskQueue
    {
        [Key]
        public int TaskQueueID { get; set; }
        public string ItemID { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public TaskStatusOption QueueStatus { get; set; } = 0; //New //Success ,//Error
        public string Message { get; set; }
        public int? NoOfRetry { get; set; } 
        public bool? Resolve { get; set; }
        #region ForeignKey
        public int PipelineTaskID { get; set; }
        public PipelineTask PipelineTask { get; set; }
        public int SyncDriverID { get; set; }
        public SyncDriver SyncDriver { get; set; }
        #endregion
    }
}
