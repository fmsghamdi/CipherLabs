using CL.ActiveEngine.Core.Data.Automation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Analytics
{
  public  class TrnsactionChart
    {
        public DateTime DateLabel { get; set; }
        public List<TrnsactionNumber> TrnsactionNumbers { get; set; }
        public string DateFormat { get; set; }
        public string CreateFormat { get; set; }
    }
    public class TrnsactionNumber
    {
        public int Total { get; set; }
        public ActionTypeOption ActionType { get; set; }
    }
}
