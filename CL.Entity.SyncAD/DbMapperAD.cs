using System.Collections.Generic;

namespace CL.Entity.SyncAD
{
    /// <summary>
    /// Map the valued from Database columns to Active Directory
    /// </summary>
    public class DbMapperAD
    {
        private readonly Dictionary<string, object> _items;
        public DbMapperAD()
        {
            _items = new Dictionary<string, object>();
        }
        public void AddItem(string key, object value)
        {
            _items.Add(key, value);
        }
        public Dictionary<string, object> GetItems()
        {
            return _items;
        }
        public string ItemName { get; set; }
        
        public string ColumnName { get; set; }
        public dynamic ColumnValue { get; set; }
        public dynamic AttributeName { get; set; }
        public object AttributeValue { get; set; }
        public int? MinLengthe { get; set; }
        public bool IsValid { get; set; } = true;
    }
}
