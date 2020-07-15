using Afas;
using Afas.AfasClient;
using Afas.Client;
using NSubstitute;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace Afas_Tests
{
    public sealed class AfasEndpointExecutionTests
    {
        private readonly HttpClient httpClient;
        private readonly IDatabaseOperations databaseOperations;

        private readonly AfasEndpointExecution systemUnderTest;
        private readonly IAfasEndpointDefinitionProvider endpointDefinitionProvider;

        public AfasEndpointExecutionTests()
        {
            databaseOperations = Substitute.For<IDatabaseOperations>();
            endpointDefinitionProvider = Substitute.For<IAfasEndpointDefinitionProvider>();
            httpClient = Substitute.For<HttpClient>();

            EndpointMetaInfo mockDefinition = new EndpointMetaInfo
            {
                Fields = new[]
                {
                    new FieldMetaInfo
                    {
                        Id = "ColumnOne",
                        DataType = AfasDataType.String,
                        Length = 50
                    },

                    new FieldMetaInfo
                    {
                        Id = "ColumnTwo",
                        DataType = AfasDataType.String,
                        Length = 50
                    }
                }
            };

            endpointDefinitionProvider.GetDefinitionAsync(Arg.Is("CostCentres"), default)
                .Returns(Task.FromResult(mockDefinition));

            systemUnderTest = new AfasEndpointExecution(httpClient, databaseOperations, endpointDefinitionProvider);
        }

        [Fact]
        public async Task AfasEndpointExecution_CallsBulkInserter_ForCostcentres()
        {
            await systemUnderTest.ExecuteAsync("CostCentres", "cost_centres", default);

            databaseOperations
                .Received(1)
                .BulkInsert(Arg.Is("cost_centres"), Arg.Any<IDataReader>());
        }

        [Fact]
        public async Task AfasEndpointExecution_AppendsPaging_ForCostcentres()
        {
            await systemUnderTest.ExecuteAsync("CostCentres", "cost_centres", default);

            httpClient
                .Received(1)
                .GetAsync(Arg.Is("CostCentres?skip=0&take=100"), Arg.Is(HttpCompletionOption.ResponseHeadersRead));
        }

        [Fact]
        public async Task AfasEndpointExecution_WillPaginate_IfNeeded()
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();

            IEnumerable<Dictionary<string, object>> mockResult = Enumerable.Range(0, 100)
                .Select(_ => dictionary);

            httpClient.FetchDataAsync(Arg.Is("CostCentres?skip=0&take=100"), default)
                .Returns(Task.FromResult(mockResult));

            await systemUnderTest.ExecuteAsync("CostCentres", "cost_centres", default);

            httpClient
                .Received(1)
                .FetchDataAsync(Arg.Is("CostCentres?skip=0&take=100"), default);

            httpClient
                .Received(1)
                .FetchDataAsync(Arg.Is("CostCentres?skip=100&take=100"), default);
        }

        [Fact]
        public async Task AfasEndpointExecution_WillNotPaginate_IfNotNeeded()
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();

            IEnumerable<Dictionary<string, object>> mockResult = Enumerable.Range(0, 80)
                .Select(_ => dictionary);

            httpClient.FetchDataAsync(Arg.Is("CostCentres?skip=0&take=100"), default)
                .Returns(Task.FromResult(mockResult));

            await systemUnderTest.ExecuteAsync("CostCentres", "cost_centres", default);

            httpClient.ReceivedWithAnyArgs(1)
                .FetchDataAsync(default, default);

            httpClient
                .Received(1)
                .FetchDataAsync(Arg.Is("CostCentres?skip=0&take=100"), default);

            httpClient
                .DidNotReceive()
                .FetchDataAsync(Arg.Is("CostCentres?skip=100&take=100"), default);
        }
    }
}