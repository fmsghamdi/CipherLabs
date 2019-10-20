using CL.ActiveEngine.Core.Models.Pipeline;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<PipelineTaskViewModel>> GetPreTasksAsync(int syncID);
        Task<IEnumerable<PipelineTaskViewModel>> GetPostTasksAsync(int syncID);
    }
}
