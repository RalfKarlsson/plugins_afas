using PluginInterface;
using System;
using System.Data;
using System.Data.SqlClient;

namespace AfasModule_Tests
{
    internal class MockConnection : BvConnection
    {
        private readonly string connectionString;

        public MockConnection(string connectionString) => this.connectionString = connectionString;

        public void BulkInsert(string targetTable, DataTable sourceTable, BvConnectionColumnMap columnMapping = null)
        {
            using (SqlConnection connection = CreateConnection())
            {
                using (SqlBulkCopy bulkCopy = GetBulkCopy(connection, targetTable))
                {
                    if (columnMapping == null)
                    {
                        foreach (object column in sourceTable.Columns)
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
            }
        }

        public void BulkInsert(string targetTable, IDataReader dataReader, BvConnectionColumnMap columnMapping = null)
        {
            using (SqlConnection connection = CreateConnection())
            {
                using (SqlBulkCopy bulkCopy = GetBulkCopy(connection, targetTable))
                {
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
            }
        }

        public void Dispose()
        {
        }

        public DataSet Query(string sql)
        {
            using (SqlConnection connection = CreateConnection())
            {
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    return FillCommand(command);
                }
            }
        }

        public DataSet Query(SqlCommand command)
        {
            using (SqlConnection connection = CreateConnection())
            {
                command.Connection = connection;

                return FillCommand(command);
            }
        }

        private static DataSet FillCommand(SqlCommand command)
        {
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                DataSet dataSet = new DataSet();

                adapter.Fill(dataSet);

                return dataSet;
            }
        }

        private SqlConnection CreateConnection()
        {
            SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();

            return connection;
        }

        private SqlBulkCopy GetBulkCopy(SqlConnection connection, string targetTable) => new SqlBulkCopy(connection)
        {
            BulkCopyTimeout = 600,
            DestinationTableName = targetTable,
        };
    }
}