using Afas.Client;
using System.Collections.Generic;
using System.Data;

namespace Afas
{
    public interface IDatabaseOperations
    {
        void DropTable(string targetTable);

        void CreateStagingTable(string targetTable, IEnumerable<FieldMetaInfo> fields);

        void BulkInsert(string targetTable, IDataReader reader);

        AfasConfiguration FetchConfiguration(string clientId);
    }
}