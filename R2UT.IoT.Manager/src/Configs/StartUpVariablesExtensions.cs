using DTx.Base.Common.Misc;
using Dae.Vault.Client.Options;
using DTx.Base.Common.AuthHttpClient;
using R2UT.IoT.Manager.Constants;

namespace R2UT.IoT.Manager.Configs;

public static class StartUpVariablesExtensions
{
    public static TokenConfiguration GetTokenConfiguration(this IConfiguration configuration)
    {
        string baseUrl = configuration.GetBaseUrl();
        var serviceCredentialsOptions = configuration.GetSettings<ServiceCredentials>();

        return new TokenConfiguration
        {
            GrantType = GrantTypes.ClientCredentials,
            ClientId = serviceCredentialsOptions.ClientId,
            ClientSecret = serviceCredentialsOptions.ClientSecret,
            TokenEndpoint = $"{baseUrl}{serviceCredentialsOptions.TokenEndpoint}",
        };
    }

    public static TokenConfiguration GetIoTManagerTokenConfiguration(this IConfiguration configuration)
    {
        string baseUrl = configuration.GetBaseUrl();
        var serviceCredentialsOptions = configuration.GetSettings<ServiceCredentials>();

        return new TokenConfiguration
        {
            GrantType = GrantTypes.ClientCredentials,
            ClientId = serviceCredentialsOptions.ClientId,
            ClientSecret = serviceCredentialsOptions.ClientSecret,
            TokenEndpoint = $"{baseUrl}{serviceCredentialsOptions.TokenEndpoint}",
        };
    }

    public static string GetBaseUrl(this IConfiguration configuration) =>
        configuration.GetSettingsFrom<GlobalConfiguration, string>(x => x.BaseUrl)!;

    public static string GetVaultUrl(this IConfiguration configuration) =>
        configuration.GetBaseUrl() +
        configuration.GetSettingsFrom<VaultServer, string>(x => x.Endpoint);

    public static string GetResourceManagerEndpoint(this IConfiguration configuration) =>
        configuration.GetSettingsFrom<Resourcesmanager, string>(x => x.Endpoint)!;

    public static ServiceCredentialsOptions GetServiceCredentialsOptions(this IConfiguration configuration) =>
        configuration.GetSection(ServiceCredentialsOptions.SectionName).Get<ServiceCredentialsOptions>()!;
}