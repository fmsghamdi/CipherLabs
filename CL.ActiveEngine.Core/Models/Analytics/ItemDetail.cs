using CL.ActiveEngine.Core.Data.Automation;
using CL.ActiveEngine.Core.Models.Logs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Analytics
{
    public class ItemDetail
    {
        public ActionTypeOption ActionType { get; set; }
        public int LogID { get; set; }
        public string JobName { get; set; }
        public DateTime CreatedAt { get; set; }
        public NewItemLog NewItemLog { get; set; }
        public UpdatedItemLog UpdatedItemLog { get; set; }

        public Dictionary<string, List<PolicyItem>> PolicyItems { get; set; }
        public string Exception { get; set; }
    }
}
