using Integration.Core;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AfasModule
{
    public class AfasPlugin : AsyncPlugin
    {
        public override string Name => "AFAS";

        public override Task ExecuteAsync(IDictionary<string, string> parameters)
        {
            PluginInterface.BvConnection bvConnection = new LockingBvConnection(Context.GetBvConnection);
            Logger logger = new Logger(bvConnection, Context.ClientId);
            Afas.Core.Database.IDatabaseOperations databaseOperations = new DatabaseOperations(bvConnection, logger);
            Afas.Core.Execution.AfasModuleExecution moduleExecution = new Afas.Core.Execution.AfasModuleExecution(databaseOperations, logger);
            return moduleExecution.ExecuteAsync(Context.ClientId, default);
        }
    }
}