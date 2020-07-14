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
            Afas.IDatabaseOperations databaseOperations = new DatabaseOperations(bvConnection);
            Afas.AfasModuleExecution moduleExecution = new Afas.AfasModuleExecution(databaseOperations, httpClient);
            return moduleExecution.ExecuteAsync(Context.ClientId, default);
        }
    }
}