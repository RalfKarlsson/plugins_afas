using Afas.Core.Definitions;

namespace Afas.Core.Http.Endpoint
{
    public interface IEndpointClientFactory
    {
        IEndpointClient CreateClient(EndpointMetaInfo endpointMetaInfo);
    }
}