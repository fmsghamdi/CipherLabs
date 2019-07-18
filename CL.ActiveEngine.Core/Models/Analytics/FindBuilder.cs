using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Analytics
{
    /// <summary>
    /// A class for finding data from logs
    /// </summary>
    public class FindBuilder
    {
        public int Type { get; set; } //Action type
        public int PageSize { get; set; } //Page size
        public int OrderBy { get; set; }// Order By Descinding or asending 
    }
}
