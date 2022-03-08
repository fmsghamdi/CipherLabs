using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Synchronize
{
    public class IndividualSync
    {
        [Required(ErrorMessage ="Select Job Name")]
        public int SyncID { get; set; }
        [Required(ErrorMessage ="Set Primary Key Values")]
        public string PrimaryKey { get; set; }
    }
}
