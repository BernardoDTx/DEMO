using DAE.IoT.Integration.Tests.Entities.Constants;
using DTx.Base.Common.AuthHttpClient;

namespace DAE.IoT.Integration.Tests.Configs;

public static class TokenConfigurationExtensions
{
    /// <summary>
    /// this configures the token configuration for the client credentials flow udsed in the web api calls
    /// </summary>
    /// <param name="settings"></param>
    /// <param name="baseUrl"></param>
    /// <returns></returns>
    public static TokenConfiguration GetClientCredentialsTokenConfiguration(this Secrets settings, string baseUrl, GrantTypes grantTypes = GrantTypes.ClientCredentials, UserCredentials? userCredentials = null) =>
        new TokenConfiguration
        {
            GrantType = grantTypes,
            ClientId = settings.ClientId,
            ClientSecret = settings.ClientSecret,
            TokenEndpoint = baseUrl + settings.TokenEndpoint,
            Username = userCredentials != null ? userCredentials.Username : null,
            Password = userCredentials != null ? userCredentials.Password : null,
        };
}