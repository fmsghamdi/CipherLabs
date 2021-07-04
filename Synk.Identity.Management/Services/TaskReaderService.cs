using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models.Pipeline;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Services
{

    public class TaskReaderService
    {
        private readonly ActiveContext _context;
        public TaskReaderService(ActiveContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<PipelineTaskViewModel>> GetPipelingTask(int syncID)
        {
            return await GetTaskList(syncID);
        }

        private async Task<IEnumerable<PipelineTaskViewModel>> GetTaskList(int syncID)
        {
            //Get sync driver id
            var pipeID =await _context.PipelineDefinitionDrivers
                .Where(p => p.SyncDriverID == syncID).Select(p => p.PipelineDefinitionID).ToListAsync();
            var tasks = new List<PipelineTaskViewModel>();
            foreach (var pipe in pipeID)
            {
              var taskItems=   await _context.PipeLineTasks

                   .Where(t => t.PipelineDefinition.PipelineDefinitionID == pipe)
                   .Select(t => new PipelineTaskViewModel
                   {
                       ContentType = t.ContentType,
                       CallWhen = t.CallWhen,
                       PayLoad = t.PayLoad,
                       Script = t.Script,
                       TaskID = t.PipelineTaskID,
                       TaskName = t.TaskName,
                       TaskType = t.TaksType
                   }).ToListAsync();
                tasks.AddRange(taskItems);
            }
            return tasks;
        }
    }
}
