using CL.Entity.SyncAD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Services
{
    public class TaskCallbackResult
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public bool HasError { get; set; }
        public List<DbMapperAD> Items { get; set; }
    }
}
