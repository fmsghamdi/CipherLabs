using CL.ActiveEngine.Core.Models.Connectors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Connectors
{
    public interface IApiReaderService
    {
        Task<string[]> ReadViewsAsync(string apiAddress);
        Task<IEnumerable<DataCatalog>> ReadColumns(string apiAddress, string viewName);
        Task<int> CountPartial(string apiAddress, string viewName, DateTime timeStamp);
        Task<int> CountFull(string apiAddress, string viewName);
        Task<string> FullSync(string apiAddress, string viewName, int skip, int pageSize);
        Task<string> PartialSync(string apiAddress, string viewName, DateTime timestamp, int skip, int pageSize);
        Task<string[]> FindItem(string appirAddress, string viewName);
        Task<string> Query(string apiAddress, string viewNam, string itemName, string queryValue);
        Task<string> ItemDetail(string apiAddress, string viewNam, string itemName, string queryValue);
    }
}
