using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync
{
    public class OutputError
    {
        public string AttributeName { get; set; }
        public object ItemValue { get; set; }
        public int? MinLength { get; set; }
    }
}
