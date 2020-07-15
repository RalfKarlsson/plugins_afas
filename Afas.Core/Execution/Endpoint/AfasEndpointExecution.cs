using Afas.Core.Database;
using Afas.Core.Http.DefinitionProvider;
using Afas.Core.Http.Endpoint;
using Afas.Core.Readers;
using System;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Afas.Core.Execution.Endpoint
{
    public sealed class AfasEndpointExecution
    {
        private readonly IDatabaseOperations databaseOperations;
        private readonly IDefinitionProvider endpointDefinitionProvider;
        private readonly IEndpointClientFactory endpointClientFactory;
        private readonly ILogger logger;

        public AfasEndpointExecution(
                IDatabaseOperations databaseOperations,
                IDefinitionProvider endpointDefinitionProvider,
                IEndpointClientFactory endpointClientFactory,
                ILogger logger
            )
        {
            this.databaseOperations = databaseOperations;
            this.endpointDefinitionProvider = endpointDefinitionProvider;
            this.endpointClientFactory = endpointClientFactory;
            this.logger = logger;
        }

        public async Task ExecuteAsync(AfasEndpointConfiguration endpoint, CancellationToken cancellationToken)
        {
            if (endpoint is null)
            {
                throw new ArgumentNullException(nameof(endpoint));
            }

            logger.Write($"Executing endpoint: {endpoint.Connector}");

            logger.Write($"[{endpoint.Connector}] Fetching definition");
            var definition = await endpointDefinitionProvider.GetDefinitionAsync(endpoint.Connector, cancellationToken);

            logger.Write($"[{endpoint.Connector}] Dropping target table {endpoint.TargetTable}");
            try
            {
                databaseOperations.DropTable(endpoint.TargetTable);
            }
            catch
            {
                // Not critical, ignore if exceptions occur.
            }

            logger.Write($"[{endpoint.Connector}] Creating target table {endpoint.TargetTable}");
            databaseOperations.CreateStagingTable(endpoint.TargetTable, definition.Fields);

            logger.Write($"[{endpoint.Connector}] Creating endpoint-specific client");
            IEndpointClient endpointClient = endpointClientFactory.CreateClient(definition);

            logger.Write($"[{endpoint.Connector}] Creating endpoint-specific reader");
            IAfasResultReaderFactory afasResultReaderFactory = new AfasResultReaderFactory(definition);

            logger.Write($"[{endpoint.Connector}] Compiling filters (if any)");
            string endpointWithFilter = CompileEndpoint(endpoint);

            int rowCount;
            int recordsFetched = 0;
            int take = endpoint.PageSize;
            do
            {
                logger.Write($"[{endpoint.Connector}] Fetching data (take: {take}, skip: {recordsFetched})");
                string paginatedEndpoint = PaginateEndpoint(endpointWithFilter, recordsFetched, take);

                var rows = await endpointClient.FetchDataAsync(paginatedEndpoint, cancellationToken);

                rowCount = rows.Count;

                recordsFetched += rowCount;

                using (IDataReader reader = afasResultReaderFactory.CreateReader(rows))
                {
                    logger.Write($"[{endpoint.Connector}] Bulk insert data");
                    databaseOperations.BulkInsert(endpoint.TargetTable, reader);
                }
            } while (rowCount >= take);

            logger.Write($"[{endpoint.Connector}] Completed");
        }

        private static string CompileEndpoint(AfasEndpointConfiguration endpoint)
        {
            if (!endpoint.Filters.Any())
            {
                return endpoint.Connector;
            }

            var fields = endpoint.Filters.Select(f => f.FieldId);
            var operators = endpoint.Filters.Select(f => f.Operator);
            var values = endpoint.Filters.Select(f => f.Value);

            return $"{endpoint.Connector}?filterfieldids={string.Join(",", fields)}&filtervalues={string.Join(",", values)}&operatortypes={string.Join(",", operators)}";
        }

        private static string PaginateEndpoint(string source, int skip, int take)
        {
            char separator = source.Contains("?") ? '&' : '?';
            return $"{source}{separator}skip={skip}&take={take}";
        }
    }
}