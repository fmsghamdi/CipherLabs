using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Web.Data.Automation
{
    public class SchemaInformationView
    {
        public const string SchemaTableView = "select TABLE_NAME from INFORMATION_SCHEMA.TABLES";
    }
}
