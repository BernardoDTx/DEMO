using DAE.Authentication.Client;
using DAE.Authentication.Client.UserManager;
using DAE.IoT.Ditto.Client;
using DAE.IoT.Integration.Tests.Entities.Constants;
using DAE.IoT.Integration.Tests.Entities.Resources;
using DAE.IoT.Manager.Client;
using DAE.IoT.Simulator.Client;
using DTx.Base.Common.AuthHttpClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DAE.IoT.Integration.Tests.Configs;

public static class DependencyInjection
{
    public static IServiceCollection ConfigureDependencyInjectionContainer
    (
        this IServiceCollection services,
        IConfigurationRoot configuration
    ) =>
    services
        .Configure<Secrets>(configuration.GetSection(ConstantStrings.CredentialsKey))
        .AddDAEAuthenticationClientResource<KCTestHelperBase>()
        .AddDAEAuthenticationClientUserManager<UserManagerClient>()
        .AddDAEAuthenticationClientUser<KCTestHelperBase>();

    public static IServiceCollection ConfigureHttpClients
    (
        this IServiceCollection services,
        Secrets secrets,
        string keyCloackBaseUrl,
        string dittoBaseUrl,
        string ioTManagerBaseUrl,
        SimulatorConfiguration nodeRedSimulatorBaseUrls,
        Users users,
        UserCredentials noderedAdminCredentials
    )
    {
        services.AddHttpClient(nameof(KCTestHelperBase), client => client.BaseAddress = new Uri(keyCloackBaseUrl + secrets.ResourcesManagerEndpoint))
            .ConfigurePrimaryHttpMessageHandler(x =>  new AuthMessageHandler(new AuthTokenStrategy(secrets
            .GetClientCredentialsTokenConfiguration(keyCloackBaseUrl)), new HttpClientHandler()));

        services.AddHttpClient(nameof(UserManagerClient), client => client.BaseAddress = new Uri(keyCloackBaseUrl + secrets.UserManagerEndpoint))
            .ConfigurePrimaryHttpMessageHandler(x =>  new AuthMessageHandler(new AuthTokenStrategy(secrets
            .GetClientCredentialsTokenConfiguration(keyCloackBaseUrl)), new HttpClientHandler()));

        services.ConfigureDittoClient<DittoSuperAdminClient>(dittoBaseUrl, secrets, keyCloackBaseUrl, users.SuperAdmin);
        services.ConfigureDittoClient<DittoIotManagerClient>(dittoBaseUrl, secrets, keyCloackBaseUrl, users.IotManager);
        services.ConfigureDittoClient<DittoRegularClient>(dittoBaseUrl, secrets, keyCloackBaseUrl, users.RegularUser);
        services.AddDittoClient<DittoAnonymousClient>(dittoBaseUrl);

        services.ConfigureManagerClient<IotManagerSuperAdminClient>(ioTManagerBaseUrl, secrets, keyCloackBaseUrl, users.SuperAdmin);
        services.ConfigureManagerClient<IotManagerIotClient>(ioTManagerBaseUrl, secrets, keyCloackBaseUrl, users.IotManager);
        services.ConfigureManagerClient<IotManagerRegularClient>(ioTManagerBaseUrl, secrets, keyCloackBaseUrl, users.RegularUser);
        services.AddManagerClient<IotManagerAnonymousClient>(ioTManagerBaseUrl, managerEndpointsPrefix: string.Empty);

        services.AddSimulatorClient<SimulatorClientInstance1>(nodeRedSimulatorBaseUrls.BaseUrlInstance1, noderedAdminCredentials.Username, noderedAdminCredentials.Password);
        services.AddSimulatorClient<SimulatorClientInstance2>(nodeRedSimulatorBaseUrls.BaseUrlInstance2, noderedAdminCredentials.Username, noderedAdminCredentials.Password);
        services.AddSimulatorClient<SimulatorClientInstance3>(nodeRedSimulatorBaseUrls.BaseUrlInstance3, noderedAdminCredentials.Username, noderedAdminCredentials.Password);
        services.AddSimulatorClient<SimulatorClientInstance4>(nodeRedSimulatorBaseUrls.BaseUrlInstance4, noderedAdminCredentials.Username, noderedAdminCredentials.Password);

        return services;
    }

    private static IServiceCollection ConfigureDittoClient<THttpClient>( this IServiceCollection services, string baseUrl, Secrets secrets, string keyCloackBaseUrl, UserCredentials credentials)
    {
        return services.AddDittoClient<THttpClient>(baseUrl, _ => new AuthMessageHandler(new AuthTokenStrategy(secrets
            .GetClientCredentialsTokenConfiguration(keyCloackBaseUrl, GrantTypes.Password, credentials)), new HttpClientHandler()));
    }

    private static IServiceCollection ConfigureManagerClient<THttpClient>( this IServiceCollection services, string baseUrl, Secrets secrets, string keyCloackBaseUrl, UserCredentials credentials)
    {
        return services.AddManagerClient<THttpClient>(baseUrl, _ => new AuthMessageHandler(new AuthTokenStrategy(secrets
            .GetClientCredentialsTokenConfiguration(keyCloackBaseUrl, GrantTypes.Password, credentials)), new HttpClientHandler()), string.Empty);
    }
}