using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Synchronize
{
    public class SyncMapping
    {
        public int MapID { get; set; }
        [Required(ErrorMessage = "Set item name")]
        public string ItemName { get; set; }

        [Required(ErrorMessage ="Set column name")]
        public string [] DbColumnName { get; set; }

        [Required(ErrorMessage = "Set AD attribute")]
        public string AdAttributeName { get; set; }

        public string Prefix { get; set; }


        public string PostFix { get; set; }

        [Required(ErrorMessage = "Select value type")]
        public SyncMappingValueOptions? ValueType { get; set; }

        public int? MinLength { get; set; }
        public string TitleCase { get; set; }

        [Required(ErrorMessage = "Set value")]
        public string FixedValue { get; set; }

        [Required(ErrorMessage ="Select table name")]
        public string TableName { get; set; }
    }
}
