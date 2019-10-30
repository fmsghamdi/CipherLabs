using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.Entity.SyncAD
{
   public class ActiveDirectoryData
    {
        public string ItemName { get; set; }
        public dynamic AttributeName { get; set; }
        public object AttributeValue { get; set; }
    }
}
