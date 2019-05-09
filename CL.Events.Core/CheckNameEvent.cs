using CL.Entity.SyncAD.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.Events.Core
{
   public class CheckNameEvent:EventBase
    {
        public override void ItemAdding(ItemEventProperties itemEventProperties)
        {
            itemEventProperties.Edit("StudentName", "Welcome"); 
           
            base.ItemAdding(itemEventProperties);
        }
        public override void ItemAdded(ItemEventProperties itemEventProperties)
        {
            base.ItemAdded(itemEventProperties);
        }
    }
}
