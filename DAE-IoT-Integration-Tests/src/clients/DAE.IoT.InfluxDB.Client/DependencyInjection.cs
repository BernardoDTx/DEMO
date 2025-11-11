using InfluxDB.Client;
using FluentValidation;
using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DAE.IoT.InfluxDB.Client.Entities.InfluxTaskEntity.Service;

namespace DAE.IoT.InfluxDB.Client;

public static class DependencyInjection
{
    public static IServiceCollection AddInfluxDBDependencies
    (
        this IServiceCollection services,
        InfluxDBSettings settings
    )
    {
        InfluxDBClient influxDbClient = new InfluxDBClient(url: settings.Url, token: settings.Token);

        services.AddSingleton(influxDbClient);
        services.AddSingleton(settings);
        AddInfluxDBServices(services);

        AddInfluxDBHttpClient(services, settings.Token, settings.Url);

        return services;
    }

    public static IServiceCollection AddInfluxDBDependencies
    (
        this IServiceCollection services,
        InfluxDBClientOptions options
    )
    {
        InfluxDBClient influxDbClient = new InfluxDBClient(options);
        services.AddSingleton(options);
        services.AddSingleton(influxDbClient);
        AddInfluxDBHttpClient(services, options.Token ?? string.Empty, options.Url ?? string.Empty);

        return services;
    }

    private static void AddInfluxDBHttpClient(IServiceCollection services, string token, string url)
    {
        services.AddHttpClient("InfluxDBClient",
            client =>
            {
                client.BaseAddress = new Uri(url);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Token", token);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            });
    }

    private static void AddInfluxDBServices(IServiceCollection services)
    {
        services.AddSingleton<IInfluxDBService, InfluxDBService>();
        services.AddSingleton<IInfluxTaskService, InfluxTaskService>();
        services.AddValidatorsFromAssemblyContaining<InfluxTaskService>(ServiceLifetime.Singleton);
    }
}