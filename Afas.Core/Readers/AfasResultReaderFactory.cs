using Afas.Core.Definitions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Afas.Core.Readers
{
    public class AfasResultReaderFactory : IAfasResultReaderFactory
    {
        private readonly IDictionary<string, int> nameToIndexMapping;
        private readonly IDictionary<int, string> indexToNameMapping;

        public AfasResultReaderFactory(EndpointMetaInfo endpointMetaInfo)
        {
            if (endpointMetaInfo == null)
            {
                throw new ArgumentNullException(nameof(endpointMetaInfo));
            }

            nameToIndexMapping = endpointMetaInfo.Fields.ToDictionary(field => field.Id, field => endpointMetaInfo.Fields.IndexOf(field));
            indexToNameMapping = endpointMetaInfo.Fields.ToDictionary(field => endpointMetaInfo.Fields.IndexOf(field), field => field.Id);
        }

        public IDataReader CreateReader(IEnumerable<object[]> rows)
        {
            return new AfasResultReader(rows, indexToNameMapping, nameToIndexMapping);
        }
    }
}