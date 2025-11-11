using DAE.Authentication.Client;
using DTx.Base.Common.AuthHttpClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using R2U.IoT.ResourcesQueue.Tests.Entities.Constants;
using R2U.IoT.ResourcesQueue.Tests.Entities.Resources;
using R2U.IoT.ResourcesQueue.Constants;
using DAE.IoT.Ditto.Client;
using DAE.IoT.Simulator.Client;

namespace R2U.IoT.ResourcesQueue.Tests.Configs;

public static class DependencyInjection
{
    private const string CredentialsKey = "ServiceCredentials";

    public static IServiceCollection ConfigureDependencyInjectionContainer
    (
        this IServiceCollection services,
        IConfigurationRoot configuration
    ) =>
    services
        .Configure<Secrets>(configuration.GetSection(CredentialsKey))
        .AddDAEAuthenticationClientResource<KCTestHelperBase>()
        .AddDAEAuthenticationClientResource<MarkResourceClient>();

    public static IServiceCollection ConfigureHttpClients
    (
        this IServiceCollection services,
        Secrets secrets,
        string keyCloackBaseUrl,
        string queueBaseUrl,
        DittoConfiguration dittoConfiguration,
        NodeRedSimulatorSettings nodeRedSimulatorSettings
    )
    {
        services.AddHttpClient(nameof(KCTestHelperBase), client => client.BaseAddress = new Uri(keyCloackBaseUrl + secrets.ResourcesManagerEndpoint))
            .ConfigurePrimaryHttpMessageHandler(_ => new AuthMessageHandler(new AuthTokenStrategy(secrets
            .GetClientCredentialsTokenConfiguration(keyCloackBaseUrl)), new HttpClientHandler()));

        services.AddHttpClient(nameof(MarkResourceClient), client => client.BaseAddress = new Uri(keyCloackBaseUrl + secrets.ResourcesManagerEndpoint))
            .ConfigurePrimaryHttpMessageHandler(_ => new AuthMessageHandler(new AuthTokenStrategy(secrets
            .GetClientCredentialsTokenConfiguration(keyCloackBaseUrl)), new HttpClientHandler()));

        services.AddHttpClient(nameof(QueueHttpClient), client => client.BaseAddress = new Uri(queueBaseUrl))
            .ConfigurePrimaryHttpMessageHandler(_ => new AuthMessageHandler(new AuthTokenStrategy(secrets
            .GetClientCredentialsTokenConfiguration(keyCloackBaseUrl)), new HttpClientHandler()));  

        services.AddSimulatorClient<SimulatorAdminClient>(nodeRedSimulatorSettings.BaseUrl, nodeRedSimulatorSettings.Username, nodeRedSimulatorSettings.Password);
  
        services.ConfigureDittoClient<DittoSuperAdminClient>(dittoConfiguration.BaseUrl, secrets, keyCloackBaseUrl, dittoConfiguration.Username, dittoConfiguration.Password);
         
        return services;
    }

    private static IServiceCollection ConfigureDittoClient<THttpClient>( this IServiceCollection services, string baseUrl, Secrets secrets, string keyCloackBaseUrl, string username, string password)
    {
        return services.AddDittoClient<THttpClient>(baseUrl, _ => new AuthMessageHandler(new AuthTokenStrategy(secrets
            .GetClientCredentialsTokenConfiguration(keyCloackBaseUrl, GrantTypes.Password, username, password)), new HttpClientHandler()));
    }
}
