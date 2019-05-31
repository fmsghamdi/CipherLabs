
using CL.Entity.SyncAD.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.Events.Core
{
    public abstract class EventBase
    {
        public EventBase()
        {

        }
      
        public virtual void ItemAdding(ItemEventProperties itemEventProperties)
        {
        }
        public virtual void ItemAdded(ItemEventProperties itemEventProperties)
        {
        }
        public virtual void ItemUpdating(ItemEventProperties itemEventProperties)
        {

        }
    }
}
