using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Module.Users.Models
{
    public class ADUserSetting
    {
        [Required(ErrorMessage ="Must Fill")]
        public string NewPassword { get; set; }
        public string ConfirmedPassword { get; set; }
    }
}
