using PluginInterface;
using System.Data;
using System.Data.SqlClient;

namespace AfasModule
{
    public sealed class LockingBvConnection : BvConnection
    {
        private readonly object synchronizationRoot = new object();
        private readonly BvConnection bvConnection;

        public LockingBvConnection(BvConnection bvConnection)
        {
            this.bvConnection = bvConnection;
        }

        public void BulkInsert(string targetTable, DataTable sourceTable, BvConnectionColumnMap columnMapping = null)
        {
            lock (synchronizationRoot)
            {
                bvConnection.BulkInsert(targetTable, sourceTable, columnMapping);
            }
        }

        public void BulkInsert(string targetTable, IDataReader dataReader, BvConnectionColumnMap columnMapping = null)
        {
            lock (synchronizationRoot)
            {
                bvConnection.BulkInsert(targetTable, dataReader, columnMapping);
            }
        }

        public DataSet Query(string sql)
        {
            lock (synchronizationRoot)
            {
                return bvConnection.Query(sql);
            }
        }

        public DataSet Query(SqlCommand cmd)
        {
            lock (synchronizationRoot)
            {
                return bvConnection.Query(cmd);
            }
        }

        public void Dispose()
        {
            bvConnection.Dispose();
        }
    }
}