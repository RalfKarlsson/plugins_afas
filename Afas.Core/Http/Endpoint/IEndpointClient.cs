using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Afas.Core.Http.Endpoint
{
    public interface IEndpointClient
    {
        Task<IList<object[]>> FetchDataAsync(string endpoint, CancellationToken cancellationToken);
    }
}