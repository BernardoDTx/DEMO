using System.Net.Http.Headers;
using System.Text;
using DAE.IoT.Simulator.Client.Entities.SimulatorEntity;
using Microsoft.Extensions.DependencyInjection;

namespace DAE.IoT.Simulator.Client;

public static class DependencyInjection
{
    public static IServiceCollection AddDAESimulatorClients<THttpClient>(this IServiceCollection services)
    {
        services.AddSingleton<ISimulatorClient<THttpClient>, SimulatorClient<THttpClient>>();

        return services;
    }

    public static IServiceCollection AddSimulatorHttpClient<THttpClient>(this IServiceCollection services, string baseUrl, string? username = null, string? password = null)
    {
        string authToken = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
        
        services.AddHttpClient(typeof(THttpClient).Name,
            client => {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authToken);
            });

        return services;
    }

    public static IServiceCollection AddSimulatorClient<THttpClient>(this IServiceCollection services, string baseUrl, string? username = null, string? password = null)
    {
        services
            .AddDAESimulatorClients<THttpClient>()
            .AddSimulatorHttpClient<THttpClient>(baseUrl, username, password);

        return services;
    }
}