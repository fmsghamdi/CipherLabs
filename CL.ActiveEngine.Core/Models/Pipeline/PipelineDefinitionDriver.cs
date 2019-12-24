using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Pipeline
{
    public class PipelineDefinitionDriver
    {
        [Key]
        public int PipelineDriverID { get; set; }

        #region ForeignKey
        
        [ForeignKey(nameof(SyncDriver))]
        public int SyncDriverID { get; set; }
        public SyncDriver SyncDriver { get; set; }
        [ForeignKey(nameof(PipelineDefinition))]
        public int PipelineDefinitionID{get;set;}
        public PipelineDefinition PipelineDefinition { get; set; }
        #endregion
        public DateTime CreatedAt { get; set; }
    }
}
