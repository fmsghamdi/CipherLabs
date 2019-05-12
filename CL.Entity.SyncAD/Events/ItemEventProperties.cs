using CL.Entity.SyncAD;
using System.Collections.Generic;
using System.Linq;

namespace CL.Entity.SyncAD.Events
{
    /// <summary>
    /// Contain the properties of itme for sync events
    /// </summary>
    public sealed class ItemEventProperties
    {
        private readonly IEnumerable<DbMapperAD> _items;
     

        public ItemEventProperties(IEnumerable<DbMapperAD> items)
        {
            _items = items;
        }
        public void Edit(string key,string value)
        {
            var _item = _items.Where(item => item.ItemName == key);
            foreach(var i in _item)
            {
                i.ColumnValue = value;
            }

        }

    }

}
