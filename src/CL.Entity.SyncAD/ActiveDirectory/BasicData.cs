using System.Collections.Generic;

namespace CL.Entity.SyncAD
{
    public class BasicData
    {
        public dynamic ItemID { get; set; }
        public int SyncID { get; set; }
        public string Password { get; set; }
        public List<DbMapperAD> Items { get; set; }
    }
}
