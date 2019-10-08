using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Pipeline
{
    /// <summary>
    /// Represent View model for pipeline taks 
    /// </summary>
    public class PipelineTaskViewModel
    {

        [Required(ErrorMessage = "Select Synchronization")]
        [Display(Name = "Synchronization Name")]
        public int SyncID { get; set; }

        [Required(ErrorMessage = "Set Task name")]
        [Display(Name = "Task Name")]
        public string TaskName { get; set; }

        [Required(ErrorMessage = "Select Task type")]
        [Display(Name = "Task Type")]
        public TaskTypeOptions TaskType { get; set; }

        [Required(ErrorMessage = "Select Call When")]
        [Display(Name = "Call When")]
        public CallOptions CallWhen { get; set; }

        [Required(ErrorMessage = "Set Payload Url")]
        [Display(Name = "Payload URL")]
        public string PayLoad { get; set; }
   

        [Required(ErrorMessage = "Select Content Type")]
        [Display(Name = "Content Type")]
        public ContentTypeOptions ContentType { get; set; }

        [Display(Name = "Secret")]
        public string Secret { get; set; }

        [Required(ErrorMessage = "Set Powershell Script")]
        [Display(Name = "PowerShell Script")]
        public string Script { get; set; }
        
        

    }
}
