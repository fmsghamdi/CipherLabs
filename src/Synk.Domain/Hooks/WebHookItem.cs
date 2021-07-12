using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.Entity.SyncAD.Hooks
{
    public class WebHookItem
    {
        public string Message { get; set; }
        public string ItemID { get; set; }
        public List<Item> Items { get; set; }
        public ADItem ActiveDirectoryItem { get; set; }
    }
    public class Item
    {
        public string ItemName { get; set; }
        public string AttributeName { get; set; }
        public string ItemValue { get; set; }
        public object AttributeValue { get; set; }
        public IEnumerable<Column> Columns { get; set; }
    }
    public class Column
    {
        public string ColumnName { get; set; }
        public object ColumnValue { get; set; }
    }
}
