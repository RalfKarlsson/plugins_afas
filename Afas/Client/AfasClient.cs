using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Afas.Client
{
    public sealed class AfasClient : IAfasClient
    {
        private readonly HttpClient httpClient;
        private readonly AfasConfiguration configuration;

        public AfasClient(HttpClient httpClient, AfasConfiguration configuration)
        {
            this.configuration = configuration;
            this.httpClient = httpClient;

            string base64encodedToken = Base64Encode(configuration.Token);

            httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"AfasToken {base64encodedToken}");
        }

        public async Task<EndpointMetaInfo> GetDefinitionAsync(string endpoint, CancellationToken cancellationToken)
        {
            HttpResponseMessage response = await httpClient.GetAsync($"{configuration.BaseUrl}/metainfo/get/{endpoint}", cancellationToken);

            response.EnsureSuccessStatusCode();

            string responseString = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<EndpointMetaInfo>(responseString);
        }

        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public async Task<IEnumerable<Dictionary<string, object>>> FetchDataAsync(string endpoint, CancellationToken cancellationToken)
        {
            EndpointMetaInfo definition = await GetDefinitionAsync(endpoint, cancellationToken);

            IDictionary<string, FieldMetaInfo> fields = definition.Fields.ToDictionary(field => field.Id);

            int fieldCount = definition.Fields.Count();

            HttpResponseMessage response = await httpClient.GetAsync($"{configuration.BaseUrl}/connectors/{endpoint}", HttpCompletionOption.ResponseHeadersRead, cancellationToken);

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

                // StartArray
                await jsonReader.ReadAsync();

                List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();

                while (await jsonReader.ReadAsync(cancellationToken) && jsonReader.TokenType != JsonToken.EndArray)
                {
                    Dictionary<string, object> row = new Dictionary<string, object>(fieldCount);

                    // Read until EndObject
                    int i = 0;
                    while (await jsonReader.ReadAsync() && jsonReader.TokenType != JsonToken.EndObject)
                    {
                        if (jsonReader.TokenType != JsonToken.PropertyName)
                        {
                            throw new InvalidOperationException();
                        }

                        string propertyName = (string)jsonReader.Value;

                        if (!fields.TryGetValue(propertyName, out var fieldDefinition))
                        {
                            // TODO: Log inconsistency, skip property
                            await jsonReader.ReadAsync();
                            continue;
                        }

                        object value;

                        switch (fieldDefinition.DataType)
                        {
                            case AfasDataType.String:
                                value = await jsonReader.ReadAsStringAsync();
                                break;

                            case AfasDataType.Decimal:
                                value = await jsonReader.ReadAsDecimalAsync();
                                break;

                            case AfasDataType.Boolean:
                                value = await jsonReader.ReadAsBooleanAsync();
                                break;

                            case AfasDataType.Date:
                                value = await jsonReader.ReadAsDateTimeAsync();
                                break;

                            case AfasDataType.Int:
                                value = await jsonReader.ReadAsInt32Async();
                                break;

                            default:
                                throw new InvalidOperationException();
                        }

                        row[propertyName] = value;
                    }

                    rows.Add(row);
                }

                return rows;
            }
        }
    }
}