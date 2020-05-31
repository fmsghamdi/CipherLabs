using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Pipeline
{
    public class PipelineDefinition
    {
        public int PipelineDefinitionID { get; set; }

        [Required(ErrorMessage = "Set pipeline name")]
        [Display(Name = "Pipeline Name")]
        public string PipelineName { get; set; }
        //[Required(ErrorMessage = "Select Synchronization Name")]
        //[Display(Name = "SynchronizationName")]
        //[ForeignKey("SyncDriver")]
        //public int SyncID { get; set; }
        //public SyncDriver SyncDriver { get; set; }

        [Display(Name = "Description")]
        public string PipeLineDescription { get; set; }

        #region Collections
        public ICollection<PipelineTask> PipeLineTasks { get; set; }
        public ICollection<PipelineDefinitionDriver> PipelineDefinitionDrivers { get; set; }
        #endregion
        #region NotMapped
        [NotMapped]
        [Required(ErrorMessage ="Select at least one job.")]
        public ICollection<int> DriverList { get; set; }
        #endregion
    }
}
