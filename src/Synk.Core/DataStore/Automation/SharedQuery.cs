using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Data.Automation
{
    public class SharedQuery
    {
        public static string TotalRowCount(string tableName)
        {
            return $"select count(1) from {tableName}";
        }
        public static string TotalRowToUpdateCount(string tableName)
        {
            return $"select count(1) from {tableName} where updaterequired=1";
        }
    }
}
