using Microsoft.Data.SqlClient;
using PluginInterface;
using System.Data;
using System.Data.Common;

namespace AfasModule;

public sealed class LockingBvConnection(BvConnection bvConnection) : BvConnection
{
    public void BulkInsert(string targetTable, DataTable sourceTable, BvConnectionColumnMap columnMapping = null)
    {
        lock (bvConnection)
        {
            bvConnection.BulkInsert(targetTable, sourceTable, columnMapping);
        }
    }

    public void BulkInsert(string targetTable, IDataReader dataReader, BvConnectionColumnMap columnMapping = null)
    {
        lock (bvConnection)
        {
            bvConnection.BulkInsert(targetTable, dataReader, columnMapping);
        }
    }

    public DataSet Query(string sql)
    {
        lock (bvConnection)
        {
            return bvConnection.Query(sql);
        }
    }

    public DataSet Query(DbCommand cmd) => Query((SqlCommand)cmd);

    public void Dispose() => bvConnection.Dispose();

    private DataSet Query(SqlCommand cmd)
    {
        lock (bvConnection)
        {
            return bvConnection.Query(cmd);
        }
    }
}