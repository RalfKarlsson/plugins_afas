using System.Collections.Generic;
using System.Linq;

namespace AfasModule.Shim.Parser
{
    public static class ArgumentParser
    {
        public static Arguments FromArgs(string[] arguments) => new Arguments()
        {
            LaunchId = arguments[0],
            ConnectionString = arguments[1],
            DataStoreLocation = arguments[2],
            ClientId = arguments[3],
            UserId = arguments[4],
            Parameters = ParseParameters(arguments[5])
        };


        private static Dictionary<string, string> ParseParameters(string value)
        {
            if (!value.StartsWith("{") || !value.EndsWith("}"))
            {
                return new Dictionary<string, string>();
            }
            value = value.Substring(1, value.Length -1);

            return value.Split(',')
                .Select(pair => pair.Split('='))
                .Where(pair => pair.Length > 1 && pair[0] != string.Empty)
                .ToDictionary(
                    keySelector => keySelector[0],
                    elementSelector => elementSelector[1]
                );
        }
    }

}
