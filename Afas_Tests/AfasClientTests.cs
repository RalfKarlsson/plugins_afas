using Afas.Client;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace Afas_Tests
{
    public sealed class AfasClientTests : IDisposable
    {
        private readonly HttpClient httpClient;
        private readonly AfasClient systemUnderTest;

        public AfasClientTests()
        {
            httpClient = new HttpClient();
            AfasConfiguration configuration = new AfasConfiguration
            {
                BaseUrl = "https://84784.rest.afas.online/ProfitRestServices",
                Token = "<token><version>1</version><data>C6BBAF6F12344C758E9AB8C9CBB73A515B1BD1864AFF5C9D57099B838D8C56AF</data></token>"
            };

            systemUnderTest = new AfasClient(httpClient, configuration);
        }

        [Fact]
        public async Task AfasClient_CanFetchDefinition_IfCorrectEndpointIsProvided()
        {
            var result = await systemUnderTest.GetDefinitionAsync("Bizview_CostCentres", default);

            Assert.Equal("Bizview_CostCentres", result.Name);
        }

        [Fact]
        public async Task AfasClient_CanFetchData_IfCorrectEndpointIsProvided()
        {
            var rows = await systemUnderTest.FetchDataAsync("Bizview_CostCentres", default);

            Assert.Equal(100, rows.Count());
        }

        public void Dispose()
        {
            httpClient.Dispose();
        }
    }
}