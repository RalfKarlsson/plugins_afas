using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Afas.Client
{
    public interface IAfasClient
    {
        Task<IEnumerable<Dictionary<string, object>>> FetchDataAsync(string endpoint, CancellationToken cancellationToken);

        Task<EndpointMetaInfo> GetDefinitionAsync(string endpoint, CancellationToken cancellationToken);
    }
}