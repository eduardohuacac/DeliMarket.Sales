using System.Text;
using System.Text.Json;

namespace DeliMarket.Sales.Web.Services;

public class NiubizService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _config;

    public NiubizService(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _httpClientFactory = httpClientFactory;
        _config = config;
    }

    public async Task<string?> GetSecurityTokenAsync()
    {
        var client = _httpClientFactory.CreateClient();
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(
            $"{_config["Niubiz:Username"]}:{_config["Niubiz:Password"]}"));

        client.DefaultRequestHeaders.Add("Authorization", $"Basic {credentials}");

        var response = await client.GetAsync(_config["Niubiz:UrlSecurity"]);
        if (!response.IsSuccessStatusCode) return null;

        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string?> GetSessionKeyAsync(string securityToken, double amount)
    {
        var client = _httpClientFactory.CreateClient();
        var merchantId = _config["Niubiz:MerchantId"];

        client.DefaultRequestHeaders.Add("Authorization", securityToken);

        var body = new
        {
            amount = amount,
            antifraud = new
            {
                clientIp = "127.0.0.1",
                merchantDefineData = new Dictionary<string, string>
                {
                    { "MDD4", "user@delimarket.com" },
                    { "MDD21", "0" },
                    { "MDD32", merchantId! },
                    { "MDD75", "Invitado" },
                    { "MDD77", "1" }
                }
            },
            channel = "web",
            currency = "PEN"
        };

        var json = JsonSerializer.Serialize(body);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var url = $"{_config["Niubiz:UrlSession"]}{merchantId}";
        var response = await client.PostAsync(url, content);

        if (!response.IsSuccessStatusCode) return null;

        var responseJson = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(responseJson);
        return doc.RootElement.GetProperty("sessionKey").GetString();
    }
}