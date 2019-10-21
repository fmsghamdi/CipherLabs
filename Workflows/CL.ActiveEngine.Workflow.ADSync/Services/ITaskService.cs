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
        Task<IEnumerable<TaskCallbackResult>> GetPreTasksAsync(IEnumerable<PipelineTaskViewModel> taskList, IEnumerable<DbMapperAD> Items);
        Task<IEnumerable<TaskCallbackResult>> GetPostTasksAsync(IEnumerable<PipelineTaskViewModel> taskList, IEnumerable<DbMapperAD> Items);
    }
}
