using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Pipeline
{
    public class PipelineTaskOutput
    {
        [Key]
        public int TaskOutputID { get; set; }
        public string ItemID { get; set; }
    
        public DateTime CreateAt { get; set; } = DateTime.Now;
        public TaskStatusOption TaskStatus { get; set; } //1 , success, 2 error 
        public string Duration { get; set; }
        public string Message { get; set; }
        public string Body { get; set; }
        #region ForeignKey            
        [ForeignKey("PipelineTask")]
        public int PipelineTaskID { get; set; }
        public PipelineTask PipelineTask { get; set; }
        #endregion
    }
}
