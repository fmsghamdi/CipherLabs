using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.Entity.SyncAD
{
    /// <summary>
    /// Map the valued from Database columns to Active Directory
    /// </summary>
    public class DbMapperAD
    {
        public string ItemName { get; set; }
        public dynamic ColumnValue { get; set; }
        public dynamic AttributeName { get; set; }
        public dynamic Prefix { get; set; }
        public dynamic Password { get; set; }
    }
}
