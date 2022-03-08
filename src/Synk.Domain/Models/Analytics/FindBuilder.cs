using CL.ActiveEngine.Core.Data.Automation;

namespace CL.ActiveEngine.Core.Models.Analytics
{
    /// <summary>
    /// A class for finding data from logs
    /// </summary>
    public class FindBuilder
    {
        public ActionTypeOption Type { get; set; } //Action type
        public int PageSize { get; set; } //Page size
        public int OrderBy { get; set; }// Order By Descinding or asending 
        public int? Page { get; set; }
        public int SyncDriverID { get; set; }
        public int Date { get; set; }
    }
}
