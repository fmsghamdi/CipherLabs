using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.Entity.SyncAD
{
    public class ADItem
    {
        public string PrimaryKey { get; set; }
        public string Message { get; set; } = "The pipeline task completed successfully";
        public List<ActiveDirectoryData> Properties { get; set; }
    }
}
