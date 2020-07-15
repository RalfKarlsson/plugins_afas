using System;
using System.Net.Http;

namespace Afas.Core
{
    public sealed class AfasHttpClientFactory
    {
        private readonly AfasConfiguration configuration;

        public AfasHttpClientFactory(AfasConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public HttpClient CreateClient()
        {
            string base64encodedToken = Base64Encode(configuration.Token);
            HttpClient httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"AfasToken {base64encodedToken}");

            if (!configuration.BaseUrl.EndsWith("/"))
            {
                configuration.BaseUrl += "/";
            }

            httpClient.BaseAddress = new Uri(configuration.BaseUrl);
            return httpClient;
        }

        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }
    }
}