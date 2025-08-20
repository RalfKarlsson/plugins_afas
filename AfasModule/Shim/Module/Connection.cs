using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using PluginInterface;
using System.Data.Common;

namespace AfasModule.Shim.Module;

public sealed class Connection(string connectionString) : BvConnection
{
    private SqlConnection CreateConnection() => new(connectionString);

    public void BulkInsert(string targetTable, DataTable sourceTable, BvConnectionColumnMap columnMapping = null) =>
        BulkInsert(targetTable, sourceTable.CreateDataReader(), columnMapping ?? GetTableMappings(sourceTable));

    public void BulkInsert(string targetTable, IDataReader dataReader, BvConnectionColumnMap columnMapping = null)
    {
        using SqlConnection connection = CreateConnection();
        connection.Open();
        SqlBulkCopy bulkCopy = new(connection)
        {
            DestinationTableName = targetTable
        };
        foreach (BvConnectionColumnBinding map in columnMapping ?? Enumerable.Empty<BvConnectionColumnBinding>())
        {
            _ = bulkCopy.ColumnMappings.Add(map.SourceColumn, map.TargetColumn);
        }
        bulkCopy.WriteToServer(dataReader);
        connection.Close();
    }
    public void Dispose() { }
    public DataSet Query(string sql)
    {
        using SqlCommand command = new(sql);
        return Query(command);
    }

    public DataSet Query(DbCommand cmd) => QueryTyped(cmd as SqlCommand);
    
    private DataSet QueryTyped(SqlCommand cmd)
    {
        if (cmd == null)
        {
            throw new InvalidOperationException();
        }

        SqlConnection connection = CreateConnection();
        cmd.Connection = connection;
        connection.Open();
        return InnerQuery(cmd);
    }

    private static DataSet InnerQuery(SqlCommand cmd)
    {
        using SqlDataAdapter adapter = new(cmd);
        DataSet dataSet = new();
        _ = adapter.Fill(dataSet);
        return dataSet;
    }

    private static BvConnectionColumnMap GetTableMappings(DataTable table)
    {
        BvConnectionColumnMap map = [];

        return table.Columns
            .Cast<DataColumn>()
            .Aggregate(
                map,
                (acc, col) =>
                {
                    acc.Add(new BvConnectionColumnBinding(col.ColumnName, col.ColumnName));
                    return acc;
                }
            );            
    }

    
}
