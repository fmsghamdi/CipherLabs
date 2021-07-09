using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models
{
    public class SyncTimer
    {
        public int SyncTimerID { get; set; }
        public string TimerName { get; set; }
        public string TimerDescription { get; set; }
        public bool Activate { get; set; }
        public DateTime? RunAt { get; set; }
        public string TimerPath { get; set; }
        public SchedulingOption Scheduling { get; set; }
        public string AssemblyName { get; set; }
    }
}
