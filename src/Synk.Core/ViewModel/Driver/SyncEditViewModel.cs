using CL.ActiveEngine.Core.Models.Synchronize;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.ViewModel.Driver
{
   public class SyncEditViewModel
    {
        public int SyncID { get; set; }
        [Required(ErrorMessage ="Set Job Name")]
        public string SyncName { get; set; }
        public string SyncDescription { get; set; }
        public SyncItemTypeOption SyncItemTypeOption { get; set; }
    }
}
