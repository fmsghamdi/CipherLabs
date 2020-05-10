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
        Task<IEnumerable<DataCatalog>> ReadColumns(string apiAddress,string viewName);
    }
}
