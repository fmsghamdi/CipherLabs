using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.User
{
    /// <summary>
    /// Driver Setting
    /// </summary>
   public interface IDriverSetting
    {
       Task<IList<DataSourceTable>> GetDbTableAsync(SyncDriver syncDriver);
    }
}
