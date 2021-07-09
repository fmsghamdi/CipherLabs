using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Web.Models
{
    public class DbSetting
    {
        public string ServerName { get; set; }
        public string DataBaseName { get; set; }
        public bool IntegratedSecurity { get; set; }
    }
}
