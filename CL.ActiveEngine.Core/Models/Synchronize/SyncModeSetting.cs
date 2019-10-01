using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Synchronize
{
   public class SyncModeSetting
    {
        public int SyncID { get; set; }
        public string SyncName { get; set; }
        [Required(ErrorMessage ="Set Sync Mode")]
        public int? ModeType { get; set; }
        public DateTime? StartFrom { get; set; }
        public DateTime? EndTo { get; set; }
        public string RunNow { get; set; }

    }
}
