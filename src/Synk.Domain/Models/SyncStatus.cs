using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models
{
    public enum SyncStatus
    {
        NotConfigured=0,
        Configured=1,
        Running,
        Completed,
        Stopped,
        Deleted
    }
}
