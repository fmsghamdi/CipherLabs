using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Connectors
{
    public class DataPagination
    {
        public string ViewName { get; set; }
        public int Skip { get; set; }
        public int PageSize { get; set; }
        public DateTime TimeStamp { get; set; }
    }
}
