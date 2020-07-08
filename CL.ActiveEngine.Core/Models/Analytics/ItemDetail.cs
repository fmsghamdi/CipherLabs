using CL.ActiveEngine.Core.Data.Automation;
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

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2227:Collection properties should be read only", Justification = "Its DTO Class")]
        public Dictionary<string, string> ADItems { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2227:Collection properties should be read only", Justification = "Its DTO class")]
        public Dictionary<string,List<PolicyItem>> PolicyItems { get; set; }
        public string Exception { get; set; }
    }
}
