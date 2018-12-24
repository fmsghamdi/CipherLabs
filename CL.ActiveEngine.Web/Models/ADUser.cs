using System;
using System.ComponentModel.DataAnnotations;

namespace CL.ActiveEngine.Web.Models
{
    /// <summary>
    /// Containt all the Acitive Directory user Information
    /// </summary>
    public class ADUser
    {
        public string FullName { get; set; }
        public string DistinguishedName { get; set; }
        public DateTime? LastLogon { get; set; }
        public DateTime? LastBadPasswordAttempt { get; set; }
        public string EmailAddress { get; set; }

        [Required(ErrorMessage ="Please enter the password")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Compare("NewPassword")]
        [DataType(DataType.Password)]
        public string ConfirmedPasswrd { get; set; }
    }
}
