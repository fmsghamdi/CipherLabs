using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CL.ActiveEngine.Web.Models
{
    /// <summary>
    /// Handle the User Transaction
    /// </summary>
    public class ADUserViewModel
    {
        [Required]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }
        [Required]
        [Compare("NewPassword")]
        public string ConfirmedPassword { get; set; }
    }
}
