using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using Microsoft.Extensions.DependencyInjection;

namespace DAE.IoT.Ditto.Client;

public static class DependencyInjection
{
    private const string DittoEndpointsPrefixDefault = "api/2";

    public static IServiceCollection AddDAEDittoClients<THttpClient>(this IServiceCollection services, string dittoEndpointsPrefix = DittoEndpointsPrefixDefault)
    {
        services.AddSingleton(new DittoEndpointPrefix<THttpClient>(dittoEndpointsPrefix));
        services.AddSingleton<IDittoClient<THttpClient>, DittoClient<THttpClient>>();

        return services;
    }

    public static IServiceCollection AddDittoHttpClient<THttpClient>(this IServiceCollection services, string dittoBaseUrl, Func<IServiceProvider, HttpMessageHandler>? configureHandler = null)
    {
        if (configureHandler != null)
        {
            SetHttpClient<THttpClient>(services, dittoBaseUrl).ConfigurePrimaryHttpMessageHandler(configureHandler);
        }
        else
        {
            SetHttpClient<THttpClient>(services, dittoBaseUrl);
        }

        return services;
    }

    private static IHttpClientBuilder SetHttpClient<THttpClient>(IServiceCollection services, string dittoBaseUrl)
    {
        return services
            .AddHttpClient(typeof(THttpClient).Name,
                client =>
                {
                    client.BaseAddress = new Uri(dittoBaseUrl);
                });
    }

    public static IServiceCollection AddDittoClient<THttpClient>(this IServiceCollection services, string dittoBaseUrl, Func<IServiceProvider, HttpMessageHandler>? configureHandler = null, string dittoEndpointsPrefix = DittoEndpointsPrefixDefault)
    {
        services
            .AddDAEDittoClients<THttpClient>(dittoEndpointsPrefix)
            .AddDittoHttpClient<THttpClient>(dittoBaseUrl, configureHandler);

        return services;
    }
}