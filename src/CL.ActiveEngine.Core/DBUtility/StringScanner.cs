using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.DBUtility
{
    public static class StringScanner
    {
        public static string TakeChar(this string name, int count)
        {
            if (name.Length <= count)
            {
                return name;
            }
            else
            {
                return name.Substring(0, count);
            }
        }
    }
}
