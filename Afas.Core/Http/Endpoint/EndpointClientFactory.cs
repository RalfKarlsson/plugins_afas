using Afas.Core.Definitions;
using System.Net.Http;

namespace Afas.Core.Http.Endpoint;

public sealed class EndpointClientFactory(HttpClient httpClient) : IEndpointClientFactory
{
    public IEndpointClient CreateClient(EndpointMetaInfo endpointMetaInfo) => new EndpointClient(endpointMetaInfo, httpClient);
}