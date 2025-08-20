using System.Collections.Generic;

namespace AfasModule.Shim.Parser
{
    public class Arguments
    {
        public string LaunchId { get; set; }
        public string ConnectionString { get; set; }
        public string DataStoreLocation { get; set; }
        public string ClientId { get; set; }
        public string UserId { get; set; }
        public Dictionary<string, string> Parameters { get; set; }
    }

}
