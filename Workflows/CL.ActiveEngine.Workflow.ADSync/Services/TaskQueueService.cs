using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models.Pipeline;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Services
{
    public class TaskQueueService : IQueueService
    {
        private readonly ITaskService _taskService;
        private readonly ActiveContext _context;
        public TaskQueueService(ITaskService taskService, ActiveContext context)
        {
            _taskService = taskService;
            _context = context;
        }
        public async Task DeQueueItemAsync()
        {
         
            int pageSize = 100;
            int total = await _context.PipelineTaskQueues.Where(t => t.QueueStatus == 0).CountAsync();
            int totalPages = (int)Math.Ceiling(total / (double)pageSize);
            for (int i = 0; i < totalPages; i++)
            {
                var queueItems = await _context.PipelineTaskQueues.Skip(i * pageSize).Take(pageSize)
                    .Select(t => new PipelineTaskViewModel {
                        CallWhen = t.PipelineTask.CallWhen,
                        ContentType = t.PipelineTask.ContentType,
                        PayLoad = t.PipelineTask.PayLoad,
                        TaskID = t.PipelineTask.PipelineTaskID,
                        SyncID = t.PipelineTask.PipelineDefinition.SyncID,
                        AttributeName = t.PipelineTask.PipelineDefinition.SyncDriver.ColumnAttributeMappings.Select(c=>c.AttributeName)
                    })
                    .ToListAsync();
                //Start calling and get result
                //_taskService.GetInsertedTasksAsync()
                //Now we need to loop 
                //load Attribute Name                
            }
            var items = await _context.PipelineTaskQueues.ToListAsync();
        }
    }
}
