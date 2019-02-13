using System.ComponentModel.DataAnnotations;

namespace CL.ActiveEngine.Core.Models
{
    public class SyncSettingViewModel
    {
        [Required(ErrorMessage = "Select the Primary Key column")]
        public string PKName { get; set; }
        [Required(ErrorMessage = "Select Order by Column")]
        public string OrderByName { get; set; }
        [Required(ErrorMessage ="Select Checker Column")]
        public string UpdateChecker { get; set; }
        [Required(ErrorMessage = "Select Scheduling time")]
        public SchedulingOption Scheduling { get; set; }
        [Required(ErrorMessage = "Select Orgnization Unit")]
        public string OUName { get; set; }
        [Required(ErrorMessage = "Select Run At ")]
        public string RunAt { get; set; }
        [Required(ErrorMessage = "Select Password Type")]
        public PaswordTypeOption PasswordType { get; set; }
        [Required(ErrorMessage = "Select Password fixed value")]
        public string PasswordFixedValue { get; set; }
        [Required(ErrorMessage = "Select Password suffix")]
        public string PasswordSuffix { get; set; }
        [Required(ErrorMessage = "Select Password suffix value")]
        public string PasswordSuffixValue { get; set; }


        [Display(Name = "Email Prefix")]
        public string EmailPrefix { get; set; }
        [Required(ErrorMessage = "Select EMail Column value")]
        [Display(Name = "Email Column")]
        public string EmailColumn { get; set; }
        [Display(Name = "Email Domain")]
        [Required(ErrorMessage = "Select Email Domain")]
        public string EmailDomain { get; set; }
    }
}
