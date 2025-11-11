using DTx.Base.Common.AuthHttpClient;
using R2U.IoT.ResourcesQueue.Tests.Entities.Constants;

namespace R2U.IoT.ResourcesQueue.Tests.Configs;

public static class TokenConfigurationExtensions
{
    /// <summary>
    /// this configures the token configuration for the client credentials flow udsed in the web api calls
    /// </summary>
    /// <param name="settings"></param>
    /// <param name="baseUrl"></param>
    /// <returns></returns>
    public static TokenConfiguration GetClientCredentialsTokenConfiguration(this Secrets settings, string baseUrl, GrantTypes grantTypes = GrantTypes.ClientCredentials, string? username = null, string? password = null) =>
        new TokenConfiguration
        {
            GrantType = grantTypes,
            ClientId = settings.ClientId,
            ClientSecret = settings.ClientSecret,
            TokenEndpoint = baseUrl + settings.TokenEndpoint,
            Username = username ?? null,
            Password = password ?? null,
        };
}
