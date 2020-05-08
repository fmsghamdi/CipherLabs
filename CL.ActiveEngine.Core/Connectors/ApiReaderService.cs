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

        public async Task<string[]> ReadColumns(string apiAddress)
        {
            var resutl = await _httpClient.GetStringAsync(new Uri(apiAddress)).ConfigureAwait(false);
            var response = JsonConvert.DeserializeObject<string[]>(resutl);
            return null;
        }

        public async Task<string[]> ReadViewsAsync(string apiAddress)
        {
            var resutl = await _httpClient.GetStringAsync(new Uri(apiAddress)).ConfigureAwait(false);
            var response = JsonConvert.DeserializeObject<string[]>(resutl);
            return null;
        }
    }
}
