using System.Collections.Generic;

namespace Afas.Core
{
    public class AfasConfiguration
    {
        public string Token { get; set; }
        public string BaseUrl { get; set; }
        public IEnumerable<AfasEndpointConfiguration> Endpoints { get; set; }
    }
}