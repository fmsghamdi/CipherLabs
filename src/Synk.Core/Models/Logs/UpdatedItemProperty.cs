using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Logs
{
    public class UpdatedItemProperty
    {
        public string ItemName { get; set; }
        public string OldItemValue { get; set; }
        public string NewItemValue { get; set; }
    }
}
