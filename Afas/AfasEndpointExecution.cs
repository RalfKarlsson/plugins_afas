using Afas.Client;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Afas
{
    public class AfasEndpointExecution
    {
        private readonly IAfasClient client;
        private readonly IDatabaseOperations databaseOperations;

        public AfasEndpointExecution(IAfasClient client, IDatabaseOperations databaseOperations)
        {
            this.databaseOperations = databaseOperations;
            this.client = client;
        }

        public async Task ExecuteAsync(string endpoint, string targetTable, CancellationToken cancellationToken)
        {
            EndpointMetaInfo endpointMetaInfo = await client.GetDefinitionAsync(endpoint, cancellationToken);

            databaseOperations.DropTable(targetTable);
            databaseOperations.CreateStagingTable(targetTable, endpointMetaInfo.Fields);

            int rowCount;
            int recordsFetched = 0;
            int take = 100; // TODO: Read from setting
            do
            {
                string paginatedEndpoint = PaginateEndpoint(endpoint, recordsFetched, take);

                var rows = await client.FetchDataAsync(paginatedEndpoint, cancellationToken);

                rowCount = rows.Count();

                recordsFetched += rowCount;

                using (IDataReader dictionaryReader = new DictionaryDataReader(rows))
                {
                    databaseOperations.BulkInsert(targetTable, dictionaryReader, endpointMetaInfo.Fields);
                }
            } while (rowCount >= take);
        }

        private string PaginateEndpoint(string source, int skip, int take)
        {
            char separator = source.Contains('?') ? '&' : '?';
            return $"{source}{separator}skip={skip}&take={take}";
        }
    }
}