using CL.Timers.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.Timers.Test
{
    public class Class1 : BaseTimer
    {
        public override void Execute(TimerProperties properties)
        {
            var logger = properties.GetLogger();
            var dic = new Dictionary<string, string>();
            dic.Add("Old ou", "path");
            logger.Information("Moved user with this info {Data}", dic);
        }
    }
}
