using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Data.Automation
{
    public class OracleDbParameter : IDbParameter
    {
        public string TableName => ":tableName";

        public string OwnerName => ":owner";
    }
}
