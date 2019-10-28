using CL.ActiveEngine.Core.Data;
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
        public TaskQueueService(ITaskService taskService,ActiveContext context)
        {
            _taskService = taskService;
            _context = context;
        }
        public async Task DeQueueItemAsync()
        {
            var items = await _context.PipelineTaskQueues.ToListAsync();
        }
    }
}
