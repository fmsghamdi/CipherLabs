using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.Entity.SyncAD.Hooks
{
    public class PreDataResult
    {
        public string Message { get; set; } = "The pipeline task completed successfully";
        public PreDataItem DataItem { get; set; }
    }
}
