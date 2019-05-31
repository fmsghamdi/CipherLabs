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
        private readonly string _password;
        private readonly EventResult _eventResult;
        public ItemEventProperties(IEnumerable<DbMapperAD> items,string password)
        {
            _items = items;
            _password = password;
            _eventResult = new EventResult();
        }
        public string ItemPassword()
        {
            return _password;
        }
      public Dictionary<string,object> ItemValueTable(string key)
        {
            var item = _items.Where(t => t.ItemName == key).FirstOrDefault();
            return item.GetItems();
        }
        public dynamic GetItem(string key)
        {
            var item = _items.Where(t => t.ItemName == key).FirstOrDefault();
            return item.ColumnValue;
        }
        public void RemoveItem(string key)
        {
            var _item = _items.Where(item => item.ItemName == key);

            foreach (var i in _item)
            {
                i.ColumnValue = null;   
            }
        }
        public void Update(string key,string value)
        {
            var _item = _items.Where(item => item.ItemName == key);
           
            foreach(var i in _item)
            {
                i.ColumnValue = value;
            }

        }
        public void RiseError(string errorMessage)
        {
             _eventResult.EventMessage = errorMessage;
            _eventResult.IsEventValide = false;

        }
        public EventResult EventValidateResult()
        {
            return _eventResult;
        }
    }

}
