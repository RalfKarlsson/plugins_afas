using Afas.Core.Database;
using Afas.Core.Execution;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PluginInterface;
using System.Threading.Tasks;

namespace AfasModule.Tests;

[TestClass]
public class UnitTest1
{
    [TestMethod]
    public Task TestMethod1()
    {
        BvConnection bvConnection = new MockConnection(@"Data Source=BVDB01\SQL2008R2DEV;Initial Catalog=afas_debug;Integrated Security=True;Pooling=False;Application Name=BvpsTest");
        bvConnection = new LockingBvConnection(bvConnection);
        FakeLogger logger = new();
        IDatabaseOperations databaseOperations = new DatabaseOperations(bvConnection, logger);
        AfasModuleExecution moduleExecution = new(databaseOperations, logger);

        return moduleExecution.ExecuteAsync("10", default);
    }
}