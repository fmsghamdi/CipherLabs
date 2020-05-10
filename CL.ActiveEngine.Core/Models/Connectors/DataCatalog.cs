using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Connectors
{
    public class DataCatalog
    {
        public string ColumnName { get; set; }
        public string DataType { get; set; }
        public bool IsPK { get; set; }
    }
}
