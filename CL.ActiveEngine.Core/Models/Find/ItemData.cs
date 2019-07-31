using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Models.Find
{
    public class ItemData
    {
        public string ItemName { get; set; }
        public string ItemValue { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int SyncDriverID { get; set; }
    }
}
