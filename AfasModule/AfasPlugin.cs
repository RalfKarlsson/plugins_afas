using Integration.Core;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AfasModule
{
    public class AfasPlugin : AsyncPlugin
    {
        public override string Name => "AFAS";

        public override Task ExecuteAsync(IDictionary<string, string> parameters)
        {
            System.Net.Http.HttpClient httpClient = new System.Net.Http.HttpClient();
            PluginInterface.BvConnection bvConnection = new LockingBvConnection(Context.GetBvConnection);
            Afas.Core.Database.IDatabaseOperations databaseOperations = new DatabaseOperations(bvConnection);
            Afas.Core.Execution.AfasModuleExecution moduleExecution = new Afas.Core.Execution.AfasModuleExecution(databaseOperations);
            return moduleExecution.ExecuteAsync(Context.ClientId, default);
        }
    }
}