using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.Entity.SyncAD.Events
{
    public class EventResult
    {
        public bool IsEventValide { get; set; } = true;//Default value
        public  string EventMessage { get; set; }
    }
}
