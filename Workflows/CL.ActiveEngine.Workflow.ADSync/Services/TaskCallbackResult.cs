using CL.Entity.SyncAD;
using CL.Entity.SyncAD.Hooks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Services
{

    public class TaskCallbackResult
    {
        public TaskCallbackResult()
        {
            TaskInfromation = new List<TaskInfromation>();
        }
        public List<TaskInfromation> TaskInfromation { get; set; }
        public PreDataResult Item { get; set; }
        public PostDataResult ADItem { get; set; }
    }
    public class TaskInfromation
    {
        public int TaskID { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public bool hasError { get; set; }
        public string Duration { get; set; }
    }
}
