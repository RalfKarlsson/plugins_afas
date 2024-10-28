using Afas.Core.Configuration;
using Afas.Core.Database;
using Afas.Core.Execution.Endpoint;
using Afas.Core.Http;
using Afas.Core.Http.DefinitionProvider;
using Afas.Core.Http.Endpoint;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Afas.Core.Execution;

/// <summary>
///     DatabaseOperations is provided externally since it is dependent on BvConnection
/// </summary>
public sealed class AfasModuleExecution(IDatabaseOperations databaseOperations, ILogger logger)
{
    public Task ExecuteAsync(string clientId, CancellationToken cancellationToken)
    {
        logger.Write("Reading Configuration");
        AfasConfiguration afasConfiguration = databaseOperations.FetchConfiguration(clientId);

        logger.Write("Authorizing");
        AfasHttpClientFactory clientFactory = new(afasConfiguration);

        HttpClient client = clientFactory.CreateClient();

        logger.Write("Creating factories");
        IEndpointClientFactory endpointClientFactory = new EndpointClientFactory(client);
        IDefinitionProvider definitionProvider = new AfasEndpointDefinitionProvider(client);

        logger.Write("Configuring tasks");
        IEnumerable<Task> tasks = afasConfiguration.Endpoints.Select(endpoint =>
        {
            AfasEndpointExecution afasEndpointExecution = new(databaseOperations, definitionProvider, endpointClientFactory, logger);
            return afasEndpointExecution.ExecuteAsync(endpoint, cancellationToken);
        });

        logger.Write("Executing endpoints");

        return Task.WhenAll(tasks);
    }
}