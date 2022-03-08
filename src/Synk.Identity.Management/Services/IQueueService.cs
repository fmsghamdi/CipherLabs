using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Services
{
   public interface IQueueService
    {
        Task  DeQueueItemAsync();
    }
}
