using Afas.Core;
using Microsoft.Data.SqlClient;
using PluginInterface;

namespace AfasModule;

/// <summary>
///     Compatibility shim
/// </summary>
internal class Logger(BvConnection connection, string clientId) : ILogger
{
    private const string InsertStatement = "INSERT INTO [cust].[afas_log] VALUES(@message, GETDATE(), @client_id)";

    public void Write(string message)
    {
        using SqlCommand command = new(InsertStatement);
        command.Parameters.AddWithValue("message", message);
        command.Parameters.AddWithValue("client_id", clientId);

        connection.Query(command);
    }
}