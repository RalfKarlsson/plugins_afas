using System.Collections.Generic;

namespace Afas.Core
{
    public class AfasEndpointConfiguration
    {
        public string TargetTable { get; set; }
        public string Connector { get; set; }
        public int PageSize { get; set; }
        public List<AfasFilter> Filters { get; } = new List<AfasFilter>();
    }
}