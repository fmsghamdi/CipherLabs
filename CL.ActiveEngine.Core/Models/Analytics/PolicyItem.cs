using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Analytics
{
   public class PolicyItem
    {
     
        public string RealName { get; set; }
        public bool IsValid { get; set; }
        public object ItemValue { get; set; }
        public int MinValue { get; set; }
    }
}
