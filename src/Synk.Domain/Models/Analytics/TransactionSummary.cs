using CL.ActiveEngine.Core.Data.Automation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Analytics
{
    public class TransactionSummary
    {
        public ActionTypeOption? ActionType { get; set; }
        public DateTime MyDay { get; set; }
        public int? TotalTransaction { get; set; }
    }
}
