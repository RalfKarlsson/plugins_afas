using System.Collections.Generic;

namespace Afas.Core.Definitions
{
    public class EndpointMetaInfo
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public IList<FieldMetaInfo> Fields { get; set; }
    }
}