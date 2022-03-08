using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Logs
{
    public class NewItemLog
    {
        public string ItemID { get; set; }
        public List<CreatedItemProperty> NewItems { get; set; } = new();

    }

}
