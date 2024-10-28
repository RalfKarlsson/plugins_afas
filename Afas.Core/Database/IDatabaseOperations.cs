using Afas.Core.Configuration;
using Afas.Core.Definitions;
using System.Collections.Generic;
using System.Data;

namespace Afas.Core.Database;

public interface IDatabaseOperations
{
    void DropTable(string targetTable);

    void CreateStagingTable(string targetTable, IEnumerable<FieldMetaInfo> fields);

    void BulkInsert(string targetTable, IDataReader reader);

    AfasConfiguration FetchConfiguration(string clientId);
}