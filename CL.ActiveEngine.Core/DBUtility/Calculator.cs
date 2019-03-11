using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.DBUtility
{
    /// <summary>
    /// Helper class contain usefule methods
    /// </summary>
    public class Calculator
    {
        public static int TotalPages(int pageSize,int totalRows)
        {
           
            return (int)Math.Ceiling(totalRows / (double)pageSize);
        }
    }
}
