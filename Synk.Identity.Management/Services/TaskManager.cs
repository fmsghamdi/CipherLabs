using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Models.Pipeline;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Services
{
    public class TaskManager
    {
        private readonly ActiveContext _context;
        private TaskReaderService taskReader;
        public TaskManager(ActiveContext context)
        {
            _context = context;
        }
        public TaskReaderService GetTaskReader()
        {
            //Load reader once
            if (taskReader == null)
                return new TaskReaderService(_context);
            return taskReader;
        }
    }
}
