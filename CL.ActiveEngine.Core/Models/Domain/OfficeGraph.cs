using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Domain
{
    public class OfficeGraph
    {
        public int OfficeGraphID { get; set; }

        [Required(ErrorMessage ="Set App name")]
        [StringLength(50,ErrorMessage ="App name must less than 50.")]
        public string AppName { get; set; }

        [StringLength(500,ErrorMessage ="Description must less than 500.")]
        public string AppDescription { get; set; }

        [Required(ErrorMessage ="Set client id.")]
        [StringLength(150,ErrorMessage ="Client id must less than 150.")]
        public string ClientID { get; set; }

        [Required(ErrorMessage = "Set client secret.")]
        [StringLength(150, ErrorMessage = "Client secret must less than 150.")]
        public string ClientSecret { get; set; }

        [Required(ErrorMessage = "Set tenant id.")]
        [StringLength(150, ErrorMessage = "Tenant id must less than 150.")]
        public string TenantID { get; set; }
    }
}
