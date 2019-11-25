using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CL.Entity.SyncAD.Hooks
{
    public class PostDataResult
    {
        public string Message { get; set; } = "The pipeline task completed successfully";
        public ADItem DataItem { get; set; }
    }
}
