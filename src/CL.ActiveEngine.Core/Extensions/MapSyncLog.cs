using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Analytics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Extensions
{
    public static class MapSyncLog
    {
        public static ItemDetail MapLogDetail(this SyncLog log)
        {
            return new ItemDetail();
        }
    }
}
