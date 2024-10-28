using Afas.Core.Definitions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Afas.Core.Http.Endpoint;

/// <summary>
///     HttpClient wrapper that uses Afas metadata to reduce memory footprint when deserializing
/// </summary>
public sealed class EndpointClient(EndpointMetaInfo endpointMetaInfo, HttpClient client) : IEndpointClient
{
    private readonly HttpClient _client = client ?? throw new ArgumentNullException(nameof(client));

    private readonly Dictionary<string, (int Ordinal, AfasDataType DataType)> _fields = GetFieldMapping(endpointMetaInfo ?? throw new ArgumentNullException(nameof(endpointMetaInfo)));

    public async Task<IList<object[]>> FetchDataAsync(string endpoint, CancellationToken cancellationToken)
    {
        HttpResponseMessage response = await _client.GetAsync($"connectors/{endpoint}", HttpCompletionOption.ResponseHeadersRead, cancellationToken);

        response.EnsureSuccessStatusCode();

        await using Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using StreamReader streamReader = new(stream);
        await using JsonTextReader jsonReader = new(streamReader);

        while (await jsonReader.ReadAsync(cancellationToken))
        {
            // Fast forward to rows-property
            if (jsonReader.TokenType == JsonToken.PropertyName && (string)jsonReader.Value == "rows")
            {
                break;
            }
        }

        // Skip StartArray
        await jsonReader.ReadAsync(cancellationToken);

        List<object[]> rows = [];

        // Read until EndArray is encountered
        while (await jsonReader.ReadAsync(cancellationToken) && jsonReader.TokenType != JsonToken.EndArray)
        {
            object[] row = new object[_fields.Count];

            // Read properties with values until EndObject is encountered
            while (await jsonReader.ReadAsync(cancellationToken) && jsonReader.TokenType != JsonToken.EndObject)
            {
                if (jsonReader.TokenType != JsonToken.PropertyName)
                {
                    throw new InvalidOperationException();
                }

                string propertyName = (string)jsonReader.Value;

                if (!_fields.TryGetValue(propertyName, out (int Ordinal, AfasDataType DataType) fieldDefinition))
                {
                    throw new InvalidDataException($"""Unexpected property "{propertyName}" encountered in response stream.""");
                }

                row[fieldDefinition.Ordinal] = await ReadValue(jsonReader, fieldDefinition.DataType);
            }

            rows.Add(row);
        }

        return rows;
    }

    private static async Task<object> ReadValue(JsonTextReader jsonReader, AfasDataType dataType) => dataType switch
    {
        AfasDataType.String => await jsonReader.ReadAsStringAsync(),
        AfasDataType.Decimal => await jsonReader.ReadAsDecimalAsync(),
        AfasDataType.Boolean => await jsonReader.ReadAsBooleanAsync(),
        AfasDataType.Date => await jsonReader.ReadAsDateTimeAsync(),
        AfasDataType.Int => await jsonReader.ReadAsInt32Async(),
        _ => throw new InvalidOperationException()
    };

    private static Dictionary<string, (int Index, AfasDataType DataType)> GetFieldMapping(EndpointMetaInfo endpointMetaInfo)
        => endpointMetaInfo.Fields.ToDictionary(field => field.Id, field => (Index: endpointMetaInfo.Fields.IndexOf(field), field.DataType));
}