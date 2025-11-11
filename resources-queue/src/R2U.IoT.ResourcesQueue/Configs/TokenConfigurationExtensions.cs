using DAE.Authentication.Common;
using DTx.Base.Common.AuthHttpClient;
using DTx.Base.Common.Misc;
using R2U.IoT.ResourcesQueue.Auth;

namespace R2U.IoT.ResourcesQueue.Configs;

public static class TokenConfigurationExtensions
{
    /// <summary>
    /// this configures the token configuration for the client credentials flow udsed in the web api calls
    /// </summary>
    /// <param name="settings"></param>
    /// <param name="baseUrl"></param>
    /// <returns></returns>
    public static TokenConfiguration GetClientCredentialsTokenConfiguration(this IConfiguration configuration)
    {
        string baseUrl = GetGlobalConfigurationBaseUrl(configuration);

        var serviceCredentialsOptions = configuration.GetSection(ServiceCredentialsOptions.SectionName).Get<ServiceCredentialsOptions>() ??
            throw new ArgumentNullException(SectionExtensions.ConfigKeyNotFoundErrMsg(ServiceCredentialsOptions.SectionName));

        return new TokenConfiguration
        {
            GrantType = GrantTypes.ClientCredentials,
            ClientId = serviceCredentialsOptions.ClientId!,
            ClientSecret = serviceCredentialsOptions.ClientSecret!,
            TokenEndpoint = $"{baseUrl}{serviceCredentialsOptions.TokenEndpoint}",
        };
    }

    public static string GetGlobalConfigurationEndpoint(IConfiguration configuration)
    {
        return configuration.GetSettingsFrom<ResourceManagerSettings, string>(x => x.Endpoint)!;
    }

    public static string GetGlobalConfigurationBaseUrl(this IConfiguration configuration)
    {
        return configuration.GetSettingsFrom<GlobalConfiguration, string>(x => x.BaseUrl)!;
    }
}