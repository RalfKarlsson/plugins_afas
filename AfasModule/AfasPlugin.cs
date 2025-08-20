using Afas.Core.Database;
using Afas.Core.Execution;
using AfasModule.Shim.Module;
using AfasModule.Shim.Parser;
using Integration.Core;
using PluginInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AfasModule;

public static class Program
{
    public static void Main(string[] args)
    {
        Arguments arguments = ArgumentParser.FromArgs(args);

        Plugin module = new AfasPlugin();

        ExecuteResult resultArguments = ExecuteModule.Execute(
            module, arguments
        );

        if (resultArguments.HasErrors)
        {
            IEnumerable<string> errors = resultArguments.GetAllArguments().Where(item => item.Key.StartsWith("ERROR"))
                .Select(item => item.Value);

            Console.Error.WriteLine(string.Join("\n", errors));
        }
    }
}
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