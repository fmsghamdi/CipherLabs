using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Utility
{
    public class ActiveDirectoryProperty
    {
        public string PropertyName { get; set; }
        
        public int? PropertyLength { get; set; }
        public bool IsSingleValue { get; set; }
    }
}
