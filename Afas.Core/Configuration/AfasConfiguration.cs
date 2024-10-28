using System.Collections.Generic;

namespace Afas.Core.Configuration;

public class AfasConfiguration
{
    public string Token { get; init; }
    public string BaseUrl { get; set; }
    public IEnumerable<AfasEndpointConfiguration> Endpoints { get; init; }
}