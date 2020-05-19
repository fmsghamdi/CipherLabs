using CL.ActiveEngine.Core.Models.Connectors;
using CL.Entity.SyncAD.Hooks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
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

        public async Task<int> CountPartial(string apiAddress, string viewName,DateTime timeStamp)
        {
            //Declare PartialCounter instance
            PartialCounter counter = new PartialCounter();
            counter.ViewName = viewName;
            counter.TimeStamp = timeStamp;
            var partialEndPoint = new Uri(new Uri(apiAddress), EndPointConstant.PartialCount);
            var content = await PostDataAsync(counter, partialEndPoint).ConfigureAwait(false);
            var totalRow = (JObject)JsonConvert.DeserializeObject<object>(content);
            return totalRow["rows"].Value<int>();
        }

        public async Task<int> CountFull(string apiAddress, string viewName)
        {
            var fullCouncEndPoint = GetEndPoint(apiAddress, EndPointConstant.FullCount);
            var content=await _httpClient.GetStringAsync(fullCouncEndPoint).ConfigureAwait(false);
            //Deserilize contet
            var totalRow = (JObject)JsonConvert.DeserializeObject<object>(content);
            return totalRow["rows"].Value<int>();
        }

        public async Task<string> FullSync(string apiAddress, string viewName,int skip,int pageSize)
        {
            var fullSyncEndPoint = GetEndPoint(apiAddress, EndPointConstant.FullSync);
            DataPagination dataPagination = new DataPagination();
            dataPagination.ViewName = viewName;
            dataPagination.PageSize = pageSize;
            dataPagination.Skip = skip;
            var content = await PostDataAsync(dataPagination, fullSyncEndPoint).ConfigureAwait(false);            
            return content;
        }
      

        public async Task<string> PartialSync(string apiAddress, string viewName, DateTime timestamp, int skip, int pageSize)
        {
            var fullSyncEndPoint = GetEndPoint(apiAddress, EndPointConstant.PartialSync);
            DataPagination dataPagination = new DataPagination();
            dataPagination.ViewName = viewName;
            dataPagination.PageSize = pageSize;
            dataPagination.TimeStamp = timestamp;
            dataPagination.Skip = skip;
            var content = await PostDataAsync(dataPagination, fullSyncEndPoint).ConfigureAwait(false);
            return content;
        }

        public async Task<string[]> FindItem(string appirAddress, string viewName)
        {
            var findEndPoint = GetEndPoint(appirAddress.Replace("metadata", "search"),string.Empty);
            var response = await PostDataAsync(viewName, findEndPoint).ConfigureAwait(false);
            var content=JsonConvert.DeserializeObject<string[]>(response);
            return content;
        }

        public async Task<string> Query(string apiAddress, string viewNam, string itemName, string queryValue)
        {
            var queryEndPoint = GetEndPoint(apiAddress.Replace("metadata", "search"), EndPointConstant.Query);
            var query = new QueryItem();
            query.ItemName = itemName;
            query.Query = queryValue;
            query.ViewName = viewNam;
            var response = await PostDataAsync(query, queryEndPoint).ConfigureAwait(false);
            return response;
        }   
        public async Task<string> ItemDetail(string apiAddress, string viewNam, string itemName, string queryValue)
        {
            var itemDetailEndPoint = GetEndPoint(apiAddress.Replace("metadata", "search"), EndPointConstant.ItemDetail);
            var query = new QueryItem();
            query.ItemName = itemName;
            query.Query = queryValue;
            query.ViewName = viewNam;
            var response = await PostDataAsync(query, itemDetailEndPoint).ConfigureAwait(false);
            return response;
        }
    }
}
