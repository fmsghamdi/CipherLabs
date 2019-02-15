using CL.ActiveEngine.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Drivers
{
    public class OracleSetting : IDbSetting
    {
        public string UserName { get; set; }
        public string Passowrd { get; set; }
        public string TnsName { get; set; }
        public string ConnectionName()
        {
            return $"Data Source={TnsName};User ID={UserName};Password={Passowrd}";
        }
    }
}
