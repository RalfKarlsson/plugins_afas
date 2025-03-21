using Afas.Core.Configuration;
using System;
using System.Net.Http;
using System.Text;

namespace Afas.Core.Http;

public sealed class AfasHttpClientFactory(AfasConfiguration configuration)
{
    public HttpClient CreateClient()
    {
        string base64EncodedToken = Base64Encode(configuration.Token);
        HttpClient httpClient = new();
        httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"AfasToken {base64EncodedToken}");

        if (!configuration.BaseUrl.EndsWith('/'))
        {
            configuration.BaseUrl += "/";
        }

        httpClient.BaseAddress = new Uri(configuration.BaseUrl);

        return httpClient;
    }

    private static string Base64Encode(string plainText)
    {
        byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);

        return Convert.ToBase64String(plainTextBytes);
    }
}