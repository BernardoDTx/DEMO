using DTx.Base.Common.AuthHttpClient;
using Microsoft.Extensions.DependencyInjection;

namespace R2UT.IoT.Ingestor.Configs;

public static class HttpClientExtensions
{
    public const string ResourcesQueueHttpClient = "ResourcesQueueHttpClient";
    public static IServiceCollection AddResourcesQueueHttpClient(this IServiceCollection services, TokenConfiguration tokenConfiguration, string baseUrl)
    {
        services.AddHttpClient(ResourcesQueueHttpClient, client =>
        {
            client.BaseAddress = new Uri(baseUrl);
        })
        .ConfigurePrimaryHttpMessageHandler(x => new AuthMessageHandler(new AuthTokenStrategy(tokenConfiguration), new HttpClientHandler()));

        return services;
    }
}
