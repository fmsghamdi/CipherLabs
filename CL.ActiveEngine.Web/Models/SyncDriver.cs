using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Web.Models
{
    public class SyncDriver
    {
        [Key]
        public int SyncDriverID { get; set; }
        public int DbType { get; set; }
        public string SyncName { get; set; }
        public string SyncDescription { get; set; }
    }
}
