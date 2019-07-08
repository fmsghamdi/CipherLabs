using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models
{
    public class ActiveDirectoryMapping
    {
        [Required(ErrorMessage ="Set item name")]
        public string ItemName { get; set; }
        public string ColumnValue { get; set; }
        public string AdAttribute { get; set; }
        public string Prefix { get; set; }
        public string PostFix { get; set; }
        public bool Dynamic { get; set; }
        public int? MinLength { get; set; }
        public string TitleCase { get; set; }
    }
}
