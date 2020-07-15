using Afas.Core.Database;
using Afas.Core.Execution.Endpoint;
using Afas.Core.Http.DefinitionProvider;
using Afas.Core.Http.Endpoint;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Afas.Core.Execution
{
    public sealed class AfasModuleExecution
    {
        private readonly IDatabaseOperations databaseOperations;

        /// <summary>
        /// DatabaseOperations is provided externally since it is dependent on BvConnection
        /// </summary>
        /// <param name="databaseOperations"></param>
        public AfasModuleExecution(IDatabaseOperations databaseOperations)
        {
            this.databaseOperations = databaseOperations;
        }

        public Task ExecuteAsync(string clientId, CancellationToken cancellationToken)
        {
            AfasConfiguration afasConfiguration = databaseOperations.FetchConfiguration(clientId);

            AfasHttpClientFactory clientFactory = new AfasHttpClientFactory(afasConfiguration);

            HttpClient client = clientFactory.CreateClient();

            IEndpointClientFactory endpointClientFactory = new EndpointClientFactory(client);

            IDefinitionProvider definitionProvider = new AfasEndpointDefinitionProvider(client);

            IEnumerable<Task> tasks = afasConfiguration.Endpoints
                .Select(e =>
                {
                    AfasEndpointExecution afasEndpointExecution = new AfasEndpointExecution(databaseOperations, definitionProvider, endpointClientFactory);
                    return afasEndpointExecution.ExecuteAsync(e.Endpoint, e.TargetTable, cancellationToken);
                });

            return Task.WhenAll(tasks);
        }
    }
}