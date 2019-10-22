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
        private readonly List<TaskInfromation> _taskInformation;
        public TaskCallbackResult()
        {
            TaskInfromation = _taskInformation;
        }
       public List<TaskInfromation> TaskInfromation { get; set; }
        public BasicData Item { get; set; }
    }
    public class TaskInfromation
    {
        public int TaskID { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public bool hasError { get; set; }
    }
}
