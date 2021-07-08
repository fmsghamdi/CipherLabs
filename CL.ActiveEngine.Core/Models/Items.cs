using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models
{
    public class Items
    {
        [Key]
        public string ItemKey { get; set; }
        public object ItemName { get; set; }
    }
}
