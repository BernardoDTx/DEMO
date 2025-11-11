using DAE.IoT.Manager.Client.Entities.Common;
using DAE.IoT.Manager.Client.Entities.DittoRouter;
using DAE.IoT.Manager.Client.Entities.TimeseriesRouter;
using Microsoft.Extensions.DependencyInjection;

namespace DAE.IoT.Manager.Client;

public static class DependencyInjection
{
    private const string IOT_MANAGER_PREFIX = "/iot-manager";

    public static IServiceCollection AddDAEManagerClients<THttpClient>(this IServiceCollection services, string managerEndpointsPrefix = IOT_MANAGER_PREFIX)
    {
        services.AddSingleton(new IoTManagerEndpointPrefix<THttpClient>(managerEndpointsPrefix));
        services.AddSingleton<IDittoRouterClient<THttpClient>, DittoRouterClient<THttpClient>>();
        services.AddSingleton<ITimeseriesRouterClient<THttpClient>, TimeseriesRouterClient<THttpClient>>();

        return services;
    }

    public static IServiceCollection AddManagerHttpClient<THttpClient>(this IServiceCollection services, string managerBaseUrl, Func<IServiceProvider, HttpMessageHandler>? configureHandler = null)
    {
        if (configureHandler != null)
        {
            SetHttpClient<THttpClient>(services, managerBaseUrl).ConfigurePrimaryHttpMessageHandler(configureHandler);
        }
        else
        {
           SetHttpClient<THttpClient>(services, managerBaseUrl);
        }

        return services;
    }

    private static IHttpClientBuilder SetHttpClient<THttpClient>(IServiceCollection services, string managerBaseUrl)
    {
        return services
            .AddHttpClient(typeof(THttpClient).Name,
                client =>
                {
                    client.BaseAddress = new Uri(managerBaseUrl);
                });
    }

    public static IServiceCollection AddManagerClient<THttpClient>(this IServiceCollection services, string managerBaseUrl, Func<IServiceProvider, HttpMessageHandler>? configureHandler = null, string managerEndpointsPrefix = IOT_MANAGER_PREFIX)
    {
        services
            .AddDAEManagerClients<THttpClient>(managerEndpointsPrefix)
            .AddManagerHttpClient<THttpClient>(managerBaseUrl, configureHandler);

        return services;
    }
}