using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Synchronize
{
    public class SyncPasswordSetting
    {
        public string SyncName { get; set; }
        [Required(ErrorMessage = "Select Password Type")]
        public PaswordTypeOption PasswordType { get; set; }
        [Required(ErrorMessage = "Select Password fixed value")]
        public string PasswordFixedValue { get; set; }
        [Required(ErrorMessage = "Select Password suffix")]
        public string PasswordSuffix { get; set; }
        [Required(ErrorMessage = "Select Password suffix value")]
        public string PasswordSuffixValue { get; set; }
    }
}
