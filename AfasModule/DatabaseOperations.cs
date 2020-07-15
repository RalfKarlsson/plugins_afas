using Afas.Core;
using Afas.Core.Database;
using Afas.Core.Definitions;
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
        private readonly ILogger logger;

        public DatabaseOperations(BvConnection connection, ILogger logger)
        {
            this.connection = connection;
            this.logger = logger;
        }

        public void BulkInsert(string targetTable, IDataReader reader)
        {
            connection.BulkInsert(targetTable, reader);
        }

        public void CreateStagingTable(string targetTable, IEnumerable<FieldMetaInfo> fields)
        {
            var columns = fields.Select(f => f.AsSqlColumnStatement());

            string columnStatement = string.Join(",\n\t", columns);

            string createStatement = $@"
CREATE TABLE {targetTable}
(
    {columnStatement}
)";

            logger.Write("Creating table: \n" + createStatement);
            connection.Query(createStatement);
        }

        public void DropTable(string targetTable) => connection.Query($"DROP TABLE {targetTable}");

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
                        Connector = (string)row["connector"],
                        TargetTable = $"[custstg].[{(string)row["target_table"]}]",
                        PageSize = (int)row["page_size"]
                    })
                    .ToList();

                foreach (DataRow row in dataSet.Tables[2].Rows)
                {
                    string connector = (string)row["connector"];

                    AfasEndpointConfiguration afasEndpoint = configuration.Endpoints.FirstOrDefault(e => e.Connector == connector);

                    if (afasEndpoint != null)
                    {
                        string fieldId = (string)row["field_id"];
                        int @operator = (int)row["operator"];
                        string value = (string)row["value"];

                        afasEndpoint.Filters.Add(new AfasFilter
                        {
                            FieldId = fieldId,
                            Operator = @operator,
                            Value = value
                        });
                    }
                }

                return configuration;
            }
        }
    }
}