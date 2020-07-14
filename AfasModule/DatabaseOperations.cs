using Afas;
using Afas.Client;
using PluginInterface;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace AfasModule
{
    public sealed class DatabaseOperations : IDatabaseOperations
    {
        private readonly BvConnection connection;

        public DatabaseOperations(BvConnection connection)
        {
            this.connection = connection;
        }

        public void BulkInsert(string targetTable, IDataReader reader, IEnumerable<FieldMetaInfo> fields)
        {
            BvConnectionColumnMap mapping = new BvConnectionColumnMap();

            foreach (var field in fields)
            {
                mapping.AddSame(field.FieldId);
            }

            connection.BulkInsert(targetTable, reader, mapping);
        }

        public void CreateStagingTable(string targetTable, IEnumerable<FieldMetaInfo> fields)
        {
            var columns = fields.Select(f => f.AsSqlColumnStatement());

            string columnStatement = string.Join(",\n\t", columns);

            string createStatement = $@"
CREATE TABLE [custstg].[{targetTable}]
(
    {columnStatement}
)";

            connection.Query(createStatement);
        }

        public void DropTable(string targetTable) => connection.Query($"DROP TABLE [custstg].[{targetTable}]");

        public AfasConfiguration FetchConfiguration(string clientId)
        {
            using (SqlCommand command = new SqlCommand("[cust].[p_get_afas_configuration]"))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("client_id", clientId);
                DataSet dataSet = connection.Query(command);

                AfasConfiguration configuration = new AfasConfiguration();

                configuration.BaseUrl = (string)dataSet.Tables[0].Rows[0]["base_url"];
                configuration.Token = (string)dataSet.Tables[0].Rows[0]["token"];

                configuration.Endpoints = dataSet.Tables[1].Rows
                    .Cast<DataRow>()
                    .Select(row => new AfasEndpointConfiguration
                    {
                        Endpoint = (string)row["endpoint"],
                        TargetTable = (string)row["target_table"],
                    });

                return configuration;
            }
        }
    }
}