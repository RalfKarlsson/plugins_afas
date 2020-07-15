using System.Threading.Tasks;
using Afas.Core.Database;
using Afas.Core.Execution;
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
            BvConnection bvConnection = new MockConnection(@"Data Source=BVDB01\SQL2008R2DEV;Initial Catalog=afas_debug;Integrated Security=True;Pooling=False;Application Name=BvpsTest");
            bvConnection = new LockingBvConnection(bvConnection);
            FakeLogger logger = new FakeLogger();
            IDatabaseOperations databaseOperations = new DatabaseOperations(bvConnection, logger);
            AfasModuleExecution moduleExecution = new AfasModuleExecution(databaseOperations, logger);
            return moduleExecution.ExecuteAsync("10", default);
        }
    }
}