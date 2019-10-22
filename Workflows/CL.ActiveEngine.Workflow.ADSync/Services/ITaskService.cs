using CL.ActiveEngine.Core.Models.Pipeline;
using CL.Entity.SyncAD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Services
{
    public interface ITaskService
    {
        Task<TaskCallbackResult> GetPreTasksAsync(IEnumerable<PipelineTaskViewModel> taskList, BasicData item);
        Task<TaskCallbackResult> GetPostTasksAsync(IEnumerable<PipelineTaskViewModel> taskList, BasicData item);
    }
}
