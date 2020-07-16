using PluginInterface;
using System.Data.SqlClient;

namespace AfasModule
{
    /// <summary>
    /// Compatibility shim
    /// </summary>
    internal class Logger : Afas.Core.ILogger
    {
        private const string insertStatement = @"
INSERT INTO [cust].[afas_log]
VALUES(@message, GETDATE(), @client_id)";

        protected BvConnection connection;
        private readonly string clientId;

        public Logger(BvConnection connection, string clientId)
        {
            this.connection = connection;
            this.clientId = clientId;
        }

        public void Write(string message)
        {
            using (var command = new SqlCommand(insertStatement))
            {
                command.Parameters.AddWithValue("message", message);
                command.Parameters.AddWithValue("client_id", clientId);
                connection.Query(command);
            }
        }
    }
}