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
        Task<string[]> ReadColumns(string apiAddress,string viewName);
    }
}
