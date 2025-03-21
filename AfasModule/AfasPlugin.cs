using Afas.Core.Database;
using Afas.Core.Execution;
using Integration.Core;
using PluginInterface;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AfasModule;

public class AfasPlugin : AsyncPlugin
{
    public override string Name => "AFAS";

    public override Task ExecuteAsync(IDictionary<string, string> parameters)
    {
        BvConnection bvConnection = new LockingBvConnection(Context.GetBvConnection);
        Logger logger = new(bvConnection, Context.ClientId);
        IDatabaseOperations databaseOperations = new DatabaseOperations(bvConnection, logger);
        AfasModuleExecution moduleExecution = new(databaseOperations, logger);

        return moduleExecution.ExecuteAsync(Context.ClientId, default);
    }
}