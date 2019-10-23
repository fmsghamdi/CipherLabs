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
        public async Task<IEnumerable<PipelineTaskViewModel>> GetPreTasksAsync(int syncID)
        {
            var tasks = await _context.PipeLineTasks

                .Where(t => t.PipelineDefinition.SyncID == syncID && (t.CallWhen == CallOptions.OnInserting || t.CallWhen == CallOptions.OnUpdating))
                .Select(t => new PipelineTaskViewModel
                {
                    ContentType = t.ContentType,
                    CallWhen = t.CallWhen,
                    PayLoad = t.PayLoad,
                    Script = t.Script,
                    TaskID=t.PipelineTaskID,
                    TaskName = t.TaskName,
                    TaskType = t.TaksType
                }).ToListAsync();
            return tasks;
        }
    }
}
