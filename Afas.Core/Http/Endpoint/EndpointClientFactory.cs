using Afas.Core.Definitions;
using System.Net.Http;

namespace Afas.Core.Http.Endpoint
{
    public sealed class EndpointClientFactory : IEndpointClientFactory
    {
        private readonly HttpClient httpClient;

        public EndpointClientFactory(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public IEndpointClient CreateClient(EndpointMetaInfo endpointMetaInfo)
        {
            return new EndpointClient(endpointMetaInfo, httpClient);
        }
    }
}