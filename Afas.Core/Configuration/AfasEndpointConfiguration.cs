using System.Collections.Generic;

namespace Afas.Core.Configuration;

public class AfasEndpointConfiguration
{
    public string TargetTable { get; init; }
    public string Connector { get; init; }
    public int PageSize { get; init; }
    public List<AfasFilter> Filters { get; } = [];
}