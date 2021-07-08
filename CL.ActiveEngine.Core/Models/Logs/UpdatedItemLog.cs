using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Logs
{
    public class UpdatedItemLog
    {
        public string ItemID { get; set; }
        public List<UpdatedItemProperty> Items { get; set; } = new();
    }
}
