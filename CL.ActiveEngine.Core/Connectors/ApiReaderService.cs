using CL.ActiveEngine.Core.Models.Connectors;
using CL.Entity.SyncAD.Hooks;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Connectors
{
    public class ApiReaderService : IApiReaderService
    {
        private readonly HttpClient _httpClient;
        public ApiReaderService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<DataCatalog>> ReadColumns(string apiAddress,string viewName)
        {
            var columnsEndPoint = GetEndPoint(apiAddress, EndPointConstant.ColumnEndPoint);
            var result =await PostDataAsync(viewName, columnsEndPoint).ConfigureAwait(false);
            var response = JsonConvert.DeserializeObject<IEnumerable<DataCatalog>>(result);
            return response;
        }

        public async Task<string[]> ReadViewsAsync(string apiAddress)
        {
            var viewsEndPoint = GetEndPoint(apiAddress, EndPointConstant.ViewEndPoint);
            var resutl = await _httpClient.GetStringAsync(viewsEndPoint).ConfigureAwait(false);
            var response = JsonConvert.DeserializeObject<string[]>(resutl);
            return response;
        }
        Uri GetEndPoint(string baseAddress, string endPointName)
        {

            var endPoint = new Uri(new Uri(baseAddress), endPointName);
            return endPoint;
        }
        public async Task<string> PostDataAsync(object value, Uri request)
        {
            var jsoncItem = JsonConvert.SerializeObject(value);
            using (var httpContent = new StringContent(jsoncItem, Encoding.UTF8, "application/json"))
            {
                var response = await _httpClient.PostAsync(request, httpContent).ConfigureAwait(false);
                var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return content;
            }
        }
    }
}
