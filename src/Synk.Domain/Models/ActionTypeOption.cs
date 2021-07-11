using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Data.Automation
{
    public enum ActionTypeOption
    {
        NoAction=0,
        Started,
        Create,
        Update,
        Error,
        Policy,
        Constraint,
        Stopped,
        Pipeline
    }
}
