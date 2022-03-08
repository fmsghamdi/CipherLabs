using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Pipeline
{
    public class PipelineSyncViewModel
    {
        public int PipelineID { get; set; }
        public string PipelineName { get; set; }
        public int SyncID { get; set; }
        public string SyncName { get; set; }
        public int NoOfTask { get; set; }
        public string PipelineDescription { get; set; }
    }
}
