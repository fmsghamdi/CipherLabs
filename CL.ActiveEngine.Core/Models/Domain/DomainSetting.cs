using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Domain
{
    public class DomainSetting
    {
        public int  DomainSettingID { get; set; }
        
        [Required(ErrorMessage ="Enter domain name")]
        public string DomainName { get; set; }
        [Required(ErrorMessage ="Enter account name")]
        public string DelegationAccountName { get; set; }
        [Required(ErrorMessage ="Enter password")]
        [DataType(DataType.Password)]
        public string DelegationPassword { get; set; }
        public DateTime JoinDate { get; set; }
    }
}
