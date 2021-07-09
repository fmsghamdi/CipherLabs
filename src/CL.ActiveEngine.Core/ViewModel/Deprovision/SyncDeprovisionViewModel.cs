using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Synchronize;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.ViewModel.Deprovision
{
    public class SyncDeprovisionViewModel
    {

        //[Required(ErrorMessage = "Select DataSource")]
        public int? SyncID { get; set; }

        public int? DataSourceID { get; set; }

        public string DataSourceName { get; set; }

        [Required(ErrorMessage = "Set Job name")]
        [Display(Name = "Job Name")]
        public string SyncName { get; set; }

        [Display(Name = "Description")]
        public string SyncDescription { get; set; }

        //[Required(ErrorMessage = "Set table name")]
        [Display(Name ="Table Name")]
        public string TableName { get; set; }
        public string UserPrincipleName { get; set; }
        public string EmployeeID { get; set; }

        //[Required(ErrorMessage = "Select AD domain")]
        public int? ADDomainID { get; set; }
        //[Required(ErrorMessage = "Select Office app")]
        public int? OfficeAppID { get; set; }
        //[Required(ErrorMessage = "Set Domain source type")]
        public DomainSourceOption DomainSourceType { get; set; }      
        public int DeleteAfter { get; set; }
        public bool? RemoveLicense { get; set; }
        public bool? RemoveGroup { get; set; }
        public string LicneseList { get; set; }
        public string GroupList { get; set; }
    }
}
