using Microsoft.Data.SqlClient;
using PluginInterface;
using System.Data;
using System.Data.Common;

namespace AfasModule.Tests;

internal class MockConnection(string connectionString) : BvConnection
{
    public void BulkInsert(string targetTable, DataTable sourceTable, BvConnectionColumnMap columnMapping = null)
    {
        using SqlConnection connection = CreateConnection();
        using SqlBulkCopy bulkCopy = GetBulkCopy(connection, targetTable);
        if (columnMapping == null)
        {
            foreach (DataColumn column in sourceTable.Columns)
            {
                bulkCopy.ColumnMappings.Add(column.ToString(), column.ToString());
            }
        }
        else
        {
            foreach (BvConnectionColumnBinding map in columnMapping)
            {
                bulkCopy.ColumnMappings.Add(map.SourceColumn, map.TargetColumn);
            }
        }

        bulkCopy.WriteToServer(sourceTable);
    }

    public void BulkInsert(string targetTable, IDataReader dataReader, BvConnectionColumnMap columnMapping = null)
    {
        using SqlConnection connection = CreateConnection();
        using SqlBulkCopy bulkCopy = GetBulkCopy(connection, targetTable);
        if (columnMapping == null)
        {
            for (int i = 0; i < dataReader.FieldCount; i++)
            {
                bulkCopy.ColumnMappings.Add(dataReader.GetName(i), dataReader.GetName(i));
            }
        }
        else
        {
            foreach (BvConnectionColumnBinding map in columnMapping)
            {
                bulkCopy.ColumnMappings.Add(map.SourceColumn, map.TargetColumn);
            }
        }

        bulkCopy.WriteToServer(dataReader);
    }

    public void Dispose()
    {
    }

    public DataSet Query(string sql)
    {
        using SqlConnection connection = CreateConnection();
        using SqlCommand command = new(sql, connection);
        return FillCommand(command);
    }

    public DataSet Query(DbCommand cmd) => Query((SqlCommand)cmd);

    private DataSet Query(SqlCommand command)
    {
        using SqlConnection connection = CreateConnection();
        command.Connection = connection;

        return FillCommand(command);
    }

    private static DataSet FillCommand(SqlCommand command)
    {
        using SqlDataAdapter adapter = new(command);
        DataSet dataSet = new();

        adapter.Fill(dataSet);

        return dataSet;
    }

    private SqlConnection CreateConnection()
    {
        SqlConnection connection = new(connectionString);

        connection.Open();

        return connection;
    }

    private static SqlBulkCopy GetBulkCopy(SqlConnection connection, string targetTable) => new(connection)
    {
        BulkCopyTimeout = 600,
        DestinationTableName = targetTable
    };
}