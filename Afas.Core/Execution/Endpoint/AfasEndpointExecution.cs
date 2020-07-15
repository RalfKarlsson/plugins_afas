using Afas.Core.Database;
using Afas.Core.Http.DefinitionProvider;
using Afas.Core.Http.Endpoint;
using Afas.Core.Readers;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Afas.Core.Execution.Endpoint
{
    public sealed class AfasEndpointExecution
    {
        private readonly IDatabaseOperations databaseOperations;
        private readonly IDefinitionProvider endpointDefinitionProvider;
        private readonly IEndpointClientFactory endpointClientFactory;

        public AfasEndpointExecution(
                IDatabaseOperations databaseOperations,
                IDefinitionProvider endpointDefinitionProvider,
                IEndpointClientFactory endpointClientFactory
            )
        {
            this.databaseOperations = databaseOperations;
            this.endpointDefinitionProvider = endpointDefinitionProvider;
            this.endpointClientFactory = endpointClientFactory;
        }

        public async Task ExecuteAsync(string endpoint, string targetTable, CancellationToken cancellationToken)
        {
            string connector = endpoint.Split(new[] { '?' }, 1)[0];

            var definition = await endpointDefinitionProvider.GetDefinitionAsync(connector, cancellationToken);

            databaseOperations.DropTable(targetTable);
            databaseOperations.CreateStagingTable(targetTable, definition.Fields);

            IEndpointClient endpointClient = endpointClientFactory.CreateClient(definition);

            IAfasResultReaderFactory afasResultReaderFactory = new AfasResultReaderFactory(definition);

            int rowCount;
            int recordsFetched = 0;
            int take = 10_000; // TODO: Read from setting
            do
            {
                string paginatedEndpoint = PaginateEndpoint(endpoint, recordsFetched, take);

                var rows = await endpointClient.FetchDataAsync(paginatedEndpoint, cancellationToken);

                rowCount = rows.Count;

                recordsFetched += rowCount;

                using (IDataReader reader = afasResultReaderFactory.CreateReader(rows))
                {
                    databaseOperations.BulkInsert(targetTable, reader);
                }
            } while (rowCount >= take);
        }

        private static string PaginateEndpoint(string source, int skip, int take)
        {
            char separator = source.Contains("?") ? '&' : '?';
            return $"{source}{separator}skip={skip}&take={take}";
        }
    }
}