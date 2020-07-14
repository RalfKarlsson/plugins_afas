using Afas.Client;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Afas
{
    public sealed class AfasModuleExecution
    {
        private readonly IDatabaseOperations databaseOperations;
        private readonly HttpClient httpClient;

        public AfasModuleExecution(IDatabaseOperations databaseOperations, HttpClient httpClient)
        {
            this.httpClient = httpClient;
            this.databaseOperations = databaseOperations;
        }

        public Task ExecuteAsync(string clientId, CancellationToken cancellationToken)
        {
            AfasConfiguration afasConfiguration = databaseOperations.FetchConfiguration(clientId);

            IAfasClient afasClient = new AfasClient(httpClient, afasConfiguration);

            IEnumerable<Task> tasks = afasConfiguration.Endpoints
                .Select(e =>
                {
                    AfasEndpointExecution afasEndpointExecution = new AfasEndpointExecution(afasClient, databaseOperations);
                    return afasEndpointExecution.ExecuteAsync(e.Endpoint, e.TargetTable, cancellationToken);
                });

            return Task.WhenAll(tasks);
        }
    }
}