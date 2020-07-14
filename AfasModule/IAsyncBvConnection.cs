using PluginInterface;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace AfasModule
{
    public interface IAsyncBvConnection
    {
        Task BulkInsert(string targetTable, DataTable sourceTable, BvConnectionColumnMap columnMapping = null, CancellationToken cancellationToken = default);
        Task BulkInsert(string targetTable, IDataReader dataReader, BvConnectionColumnMap columnMapping = null, CancellationToken cancellationToken = default);
        Task<DataSet> Query(SqlCommand command, CancellationToken cancellationToken);
        Task<DataSet> QueryAsync(string sql, CancellationToken cancellationToken);
    }
}