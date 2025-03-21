using Afas.Core.Definitions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Afas.Core.Readers;

public class AfasResultReaderFactory
{
    private readonly IDictionary<string, int> _nameToIndexMapping;
    private readonly IDictionary<int, string> _indexToNameMapping;

    public AfasResultReaderFactory(EndpointMetaInfo endpointMetaInfo)
    {
        ArgumentNullException.ThrowIfNull(endpointMetaInfo);

        _nameToIndexMapping = endpointMetaInfo.Fields.ToDictionary(field => field.Id, endpointMetaInfo.Fields.IndexOf);
        _indexToNameMapping = endpointMetaInfo.Fields.ToDictionary(endpointMetaInfo.Fields.IndexOf, field => field.Id);
    }

    public IDataReader CreateReader(IEnumerable<object[]> rows) => new AfasResultReader(rows, _indexToNameMapping, _nameToIndexMapping);
}