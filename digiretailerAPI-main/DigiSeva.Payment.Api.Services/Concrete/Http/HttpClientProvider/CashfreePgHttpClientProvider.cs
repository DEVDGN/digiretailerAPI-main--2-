using DigiSeva.Payment.Api.Models.AppSettings;
using DigiSeva.Payment.Api.Services.Interfaces.Http;

namespace DigiSeva.Payment.Api.Services.Concrete.Http.HttpClientProvider;

public class CashfreePgHttpClientProvider : IHttpClientProvider
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly CashfreeConfig _configModel;
    public CashfreePgHttpClientProvider(IHttpClientFactory httpClientFactory, CashfreeConfig configModel)
    {
        _httpClientFactory = httpClientFactory;
        _configModel = configModel;
    }

    public HttpClient GetHttpClient()
    {
        HttpClient httpClient = _httpClientFactory.CreateClient();
        httpClient.BaseAddress = new Uri(_configModel.BaseUrl);

        httpClient.DefaultRequestHeaders.Add("x-client-id", _configModel.ClientId);
        httpClient.DefaultRequestHeaders.Add("x-client-secret", _configModel.Secret);
        httpClient.DefaultRequestHeaders.Add("x-api-version", _configModel.Vesrion);

        return httpClient;
    }
}
