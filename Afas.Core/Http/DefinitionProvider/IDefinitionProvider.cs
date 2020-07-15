using Afas.Core.Definitions;
using System.Threading;
using System.Threading.Tasks;

namespace Afas.Core.Http.DefinitionProvider
{
    public interface IDefinitionProvider
    {
        Task<EndpointMetaInfo> GetDefinitionAsync(string endpoint, CancellationToken cancellationToken);
    }
}