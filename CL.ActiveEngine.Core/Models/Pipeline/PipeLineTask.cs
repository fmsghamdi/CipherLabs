using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Pipeline
{
    public class PipelineTask
    {
        public int PipelineTaskID { get; set; }


        [Required(ErrorMessage = "Set Task name")]
        [Display(Name = "Task Name")]
        public string TaskName { get; set; }

        [Required(ErrorMessage = "Select Task type")]
        [Display(Name = "Task Type")]
        public TaskTypeOptions TaksType { get; set; }

        [Required(ErrorMessage = "Select Action Type")]
        [Display(Name = "Call When")]
        public CallOptions CallWhen { get; set; }

        #region Optional
        public string PayLoad { get; set; }
        public ContentTypeOptions ContentType { get; set; }
        public string Secret { get; set; }
        public string Script { get; set; }
        #endregion

        #region FK

        [ForeignKey("PipelineDefinition")]
        public int DefinitionID { get; set; }
        public PipelineDefinition PipelineDefinition { get; set; }
        #endregion
    }
}
