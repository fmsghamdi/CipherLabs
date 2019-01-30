using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models
{
    public class ActiveDirectoryMapping
    {
        public bool columnSelected { get; set; }
        public string name { get; set; }
        public string prefix { get; set; }
        public int Order { get; set; }
        public string ad { get; set; }
    }
}
