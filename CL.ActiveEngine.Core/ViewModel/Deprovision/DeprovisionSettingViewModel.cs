using CL.ActiveEngine.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.ViewModel.Deprovision
{
    public class DeprovisionSettingViewModel
    {
        [Required(ErrorMessage ="Select job name.")]
        public string SyncName { get; set; }
        [Required(ErrorMessage ="Select DataSource type")]
        public int? SyncID { get; set; }
        public string SyncDescription { get; set; }
        [Required(ErrorMessage = "Select table name.")]
        public string TableName { get; set; }
        [Required(ErrorMessage = "SelectEmployeeID")]
        public string EmployeeID { get; set; }
        public SchedulingOption Scheduling { get; set; }
        [Required(ErrorMessage = "Select Run At ")]
        public DateTime RunAt { get; set; }
    }
}
