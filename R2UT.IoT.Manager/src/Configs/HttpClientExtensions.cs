using R2UT.IoT.Manager.Auth;
using DTx.Base.Common.AuthHttpClient;
using R2UT.IoT.Manager.Entities.Common;

namespace R2UT.IoT.Manager.Configs;

public static class HttpClientExtensions
{
    public static IServiceCollection AddDAEAuthenticationClientCheckPermissionsWithUserIdHttpClient(this IServiceCollection services, IConfiguration configuration)
    {
        var resourceManagerUri = configuration.GetResourceManagerUri();

        services.AddHttpClient(typeof(AuthServerProvider).Name, client =>
        {
            client.BaseAddress = resourceManagerUri;
        })
        .ConfigurePrimaryHttpMessageHandler((IServiceProvider x) =>
            x.GetRequiredService<UserBearerTokenHandler>());

        return services;
    }

    public static IServiceCollection AddTenantManagerHttpClient(this IServiceCollection services, IConfiguration configuration)
    {
        var uri = new Uri(configuration.GetBaseUrl());

        services.AddHttpClient(HttpClients.TenantManager, client =>
        {
            client.BaseAddress = uri;
        })
        .ConfigurePrimaryHttpMessageHandler((IServiceProvider x) =>
            x.GetRequiredService<AuthMessageHandler>());

        return services;
    }

    public static IServiceCollection AddSSEHttpClient(this IServiceCollection services)
    {
        services.AddHttpClient(HttpClients.SSEClient, client =>
        {
            client.DefaultRequestHeaders.Accept.Add(new(EventStreamMediaType));
        })
        .ConfigurePrimaryHttpMessageHandler((IServiceProvider x) =>
            x.GetRequiredService<AuthTokenHandler>());

        return services;
    }

    public static IServiceCollection AddDittoProxyHttpClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient(HttpClients.DittoProxy, c => { })
            .ConfigurePrimaryHttpMessageHandler((IServiceProvider x) => x
            .GetRequiredService<AuthTokenHandler>());

        return services;
    }
    
    public static IServiceCollection AddWebhookSenderHttpClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient(HttpClients.WebhookSender, c => { })
            .ConfigurePrimaryHttpMessageHandler((IServiceProvider x) =>
                x.GetRequiredService<AuthMessageHandler>());

        return services;
    }

    private static Uri GetResourceManagerUri(this IConfiguration configuration)
    {
        string baseUrl = configuration.GetBaseUrl();
        string endpointsPrefix = configuration.GetResourceManagerEndpoint();

        return new Uri(baseUrl + endpointsPrefix);
    }
}