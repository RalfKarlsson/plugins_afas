using Afas.Core.Definitions;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Afas.Core.Http.DefinitionProvider
{
    public sealed class AfasEndpointDefinitionProvider : IDefinitionProvider
    {
        private readonly HttpClient httpClient;

        public AfasEndpointDefinitionProvider(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<EndpointMetaInfo> GetDefinitionAsync(string endpoint, CancellationToken cancellationToken)
        {
            HttpResponseMessage response = await httpClient.GetAsync($"metainfo/get/{endpoint}", cancellationToken);
            response.EnsureSuccessStatusCode();
            string responseString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<EndpointMetaInfo>(responseString);
        }
    }
}