using PluginInterface;

namespace AfasModule.Shim.Module
{
    public class Context : IBvContext
    {
        public string UserId { get; set; }

        public string ClientId { get; set; }

        public BvConnection GetBvConnection { get; set; }

        public string GetDatastoreLocation { get; set; }
    }

}
