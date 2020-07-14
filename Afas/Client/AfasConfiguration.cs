using System.Collections.Generic;

namespace Afas.Client
{
    public class AfasConfiguration
    {
        public string BaseUrl { get; set; }
        public string Token { get; set; }
        public IEnumerable<AfasEndpointConfiguration> Endpoints { get; set; }
    }
}