using static R2UT.IoT.Manager.Entities.CachedObjects.Ditto.DittoHttpClientFactory;

namespace R2UT.IoT.Manager.Entities.CachedObjects.Ditto;

public class DittoHttpClientFactory
(
    IHttpClientFactory httpClientFactory,
    DittoHttpClientSettings settings
) 
    : IHttpClientFactory
{
    private IHttpClientFactory _httpClientFactory = httpClientFactory;
    private DittoHttpClientSettings _settings = settings;

    public HttpClient CreateClient(string name)
    {
        var client = _httpClientFactory.CreateClient(name);
        client.BaseAddress = new Uri(_settings.BaseUrl);
        client.DefaultRequestHeaders.Add("Accept", "application/json");

        return client;
    }

    public record DittoHttpClientSettings(string BaseUrl);
}