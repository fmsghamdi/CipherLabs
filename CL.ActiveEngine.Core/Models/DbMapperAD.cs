using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models
{
    /// <summary>
    /// Map the valued from Database columns to Active Directory
    /// </summary>
    public class DbMapperAD
    {
        public dynamic ColumnValue { get; set; }
        public dynamic AttributeName { get; set; }
        public dynamic Prefix { get; set; }
        public dynamic Password { get; set; }
    }
}
