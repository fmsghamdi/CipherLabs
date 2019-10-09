using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Pipeline
{
    public class PipelineDefinition
    {
        public int PipelineDefinitionID { get; set; }
        [Required(ErrorMessage = "Select Synchronization Name")]
        [Display(Name = "SynchronizationName")]
        public string SyncID { get; set; }
        
        [Display(Name ="Description")]
        public string PipeLineDescription { get; set; }
        
    }
}
