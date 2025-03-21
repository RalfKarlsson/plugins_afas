using Afas.Core.Configuration;
using Afas.Core.Database;
using Afas.Core.Definitions;
using Afas.Core.Http.DefinitionProvider;
using Afas.Core.Http.Endpoint;
using Afas.Core.Readers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Afas.Core.Execution.Endpoint;

public sealed class AfasEndpointExecution(
    IDatabaseOperations databaseOperations,
    IDefinitionProvider endpointDefinitionProvider,
    IEndpointClientFactory endpointClientFactory,
    ILogger logger
)
{
    private int _recordsFetched;
    private int _take;

    public async Task ExecuteAsync(AfasEndpointConfiguration endpoint, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(endpoint);

        _take = endpoint.PageSize;

        // Set it to negative the take value so the first iteration will end up on skip 0.
        _recordsFetched = -_take;

        logger.Write($"Executing endpoint: {endpoint.Connector}");

        logger.Write($"[{endpoint.Connector}] Fetching definition");
        EndpointMetaInfo definition = await endpointDefinitionProvider.GetDefinitionAsync(endpoint.Connector, cancellationToken);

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
        AfasResultReaderFactory afasResultReaderFactory = new(definition);

        logger.Write($"[{endpoint.Connector}] Compiling filters (if any)");
        string endpointWithFilter = CompileEndpoint(endpoint);

        const int concurrency = 5;
        bool fetchMore = true;
        IEnumerable<Task> tasks = Enumerable.Range(0, concurrency).Select(async _ =>
        {
            while (fetchMore)
            {
                int skip = Interlocked.Add(ref _recordsFetched, _take);

                string paginatedEndpoint = PaginateEndpoint(endpointWithFilter, skip, _take);

                IList<object[]> rows = await endpointClient.FetchDataAsync(paginatedEndpoint, cancellationToken);

                fetchMore = fetchMore && rows.Count >= _take;

                using IDataReader reader = afasResultReaderFactory.CreateReader(rows);

                databaseOperations.BulkInsert(endpoint.TargetTable, reader);
            }
        });

        await Task.WhenAll(tasks);

        logger.Write($"[{endpoint.Connector}] Completed");
    }

    private static string CompileEndpoint(AfasEndpointConfiguration endpoint)
    {
        if (endpoint.Filters.Count == 0)
        {
            return endpoint.Connector;
        }

        IEnumerable<string> fields = endpoint.Filters.Select(f => f.FieldId);
        IEnumerable<int> operators = endpoint.Filters.Select(f => f.Operator);
        IEnumerable<string> values = endpoint.Filters.Select(f => f.Value);

        return $"{endpoint.Connector}?filterfieldids={string.Join(",", fields)}&filtervalues={string.Join(",", values)}&operatortypes={string.Join(",", operators)}";
    }

    private static string PaginateEndpoint(string source, int skip, int take)
    {
        char separator = source.Contains('?') ? '&' : '?';

        return $"{source}{separator}skip={skip}&take={take}";
    }
}