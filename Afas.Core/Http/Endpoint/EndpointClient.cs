using Afas.Core.Definitions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Afas.Core.Http.Endpoint
{
    /// <summary>
    /// HttpClient wrapper that uses Afas metadata to reduce memory footprint when deserializing
    /// </summary>
    public sealed class EndpointClient : IEndpointClient
    {
        private readonly HttpClient client;
        private readonly Dictionary<string, (int Ordinal, AfasDataType DataType)> fields;

        public EndpointClient(EndpointMetaInfo endpointMetaInfo, HttpClient client)
        {
            this.client = client ?? throw new ArgumentNullException(nameof(client));
            fields = GetFieldMapping(endpointMetaInfo ?? throw new ArgumentNullException(nameof(endpointMetaInfo)));
        }

        public async Task<IList<object[]>> FetchDataAsync(string endpoint, CancellationToken cancellationToken)
        {
            HttpResponseMessage response = await client.GetAsync($"connectors/{endpoint}", HttpCompletionOption.ResponseHeadersRead, cancellationToken);

            response.EnsureSuccessStatusCode();

            using (var stream = await response.Content.ReadAsStreamAsync())
            using (var streamReader = new StreamReader(stream))
            using (var jsonReader = new JsonTextReader(streamReader))
            {
                while (await jsonReader.ReadAsync())
                {
                    // Fast forward to rows-property
                    if (jsonReader.TokenType == JsonToken.PropertyName && "rows" == (string)jsonReader.Value)
                    {
                        break;
                    }
                }

                // Skip StartArray
                await jsonReader.ReadAsync();

                List<object[]> rows = new List<object[]>();

                // Read until EndArray is encountered
                while (await jsonReader.ReadAsync(cancellationToken) && jsonReader.TokenType != JsonToken.EndArray)
                {
                    object[] row = new object[fields.Count];

                    // Read properties with values until EndObject is encountered
                    while (await jsonReader.ReadAsync() && jsonReader.TokenType != JsonToken.EndObject)
                    {
                        if (jsonReader.TokenType != JsonToken.PropertyName)
                        {
                            throw new InvalidOperationException();
                        }

                        string propertyName = (string)jsonReader.Value;

                        if (!fields.TryGetValue(propertyName, out var fieldDefinition))
                        {
                            throw new InvalidDataException($@"Unexpected property ""{propertyName}"" encountered in response stream.");
                        }

                        row[fieldDefinition.Ordinal] = await ReadValue(jsonReader, fieldDefinition.DataType);
                    }

                    rows.Add(row);
                }

                return rows;
            }
        }

        private static async Task<object> ReadValue(JsonTextReader jsonReader, AfasDataType dataType)
        {
            switch (dataType)
            {
                case AfasDataType.String:
                    return await jsonReader.ReadAsStringAsync();

                case AfasDataType.Decimal:
                    return await jsonReader.ReadAsDecimalAsync();

                case AfasDataType.Boolean:
                    return await jsonReader.ReadAsBooleanAsync();

                case AfasDataType.Date:
                    return await jsonReader.ReadAsDateTimeAsync();

                case AfasDataType.Int:
                    return await jsonReader.ReadAsInt32Async();

                default:
                    throw new InvalidOperationException();
            }
        }

        private static Dictionary<string, (int Index, AfasDataType DataType)> GetFieldMapping(EndpointMetaInfo endpointMetaInfo)
        {
            return endpointMetaInfo.Fields
                            .ToDictionary(
                                keySelector: field => field.Id,
                                elementSelector: field => (Index: endpointMetaInfo.Fields.IndexOf(field), field.DataType)
                            );
        }
    }
}