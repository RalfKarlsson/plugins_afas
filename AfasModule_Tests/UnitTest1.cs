using System;
using System.Threading.Tasks;
using Afas;
using AfasModule;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PluginInterface;

namespace AfasModule_Tests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public Task TestMethod1()
        {
            PluginInterface.BvConnection bvConnection = new MockConnection(@"Data Source=BVDB01\SQL2008R2DEV;Initial Catalog=afas_debug;Integrated Security=True;Pooling=False;Application Name=BvpsTest");
            bvConnection = new LockingBvConnection(bvConnection);
            Afas.IDatabaseOperations databaseOperations = new DatabaseOperations(bvConnection);
            System.Net.Http.HttpClient httpClient = new System.Net.Http.HttpClient();
            Afas.AfasModuleExecution moduleExecution = new AfasModuleExecution(databaseOperations, httpClient);
            return moduleExecution.ExecuteAsync("10", default);
        }
    }
}