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
        Task<TaskCallbackResult> GetInsertingTasksAsync(IEnumerable<PipelineTaskViewModel> taskList, BasicData item);
        Task<TaskCallbackResult> GetUpdatingTasksAsync(IEnumerable<PipelineTaskViewModel> taskList, BasicData item);

        Task<TaskCallbackResult> GetInsertedTasksAsync(PipelineTaskViewModel task, ADItem item);
        Task<TaskCallbackResult> GetUpdatedTasksAsync(PipelineTaskViewModel task, ADItem item);
        void ClearTask();
    }
}
