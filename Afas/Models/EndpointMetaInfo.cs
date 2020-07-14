using System.Collections.Generic;

namespace Afas
{
    public class EndpointMetaInfo
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public IEnumerable<FieldMetaInfo> Fields { get; set; }
    }
}