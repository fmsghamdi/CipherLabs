using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Data.Automation
{
    /// <summary>
    /// Parameter list based on provider
    /// </summary>
   public interface IDbParameter
    {
        string TableName { get; }
        string OwnerName { get; }
    }
}
