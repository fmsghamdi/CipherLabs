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
        public int SyncID { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int QueueStatus { get; set; } = 0;

        //#region ForeignKey
        //public int PipelineTaskID { get; set; }
        //public PipelineTask PipelineTask { get; set; } 
        //#endregion
    }
}
