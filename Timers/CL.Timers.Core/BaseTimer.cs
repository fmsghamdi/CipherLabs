using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.Timers.Core
{
    public abstract class BaseTimer
    {
        public abstract void Execute(TimerProperties properties);
    }
}
