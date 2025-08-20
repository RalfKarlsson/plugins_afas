using PluginInterface;
using AfasModule.Shim.Parser;

namespace AfasModule.Shim.Module
{
    public static class ExecuteModule
    {
        public static ExecuteResult Execute(
            IModule module,
            Arguments arguments
        )
        {
            module.Context = new Context
            {
                ClientId = arguments.ClientId,
                UserId = arguments.UserId,
                GetBvConnection = new Connection(arguments.ConnectionString),
            };

            ExecuteResult resultArguments = new ExecuteResult();

            module.Execute("", arguments.Parameters, resultArguments);

            return resultArguments;
        }
    }

}
