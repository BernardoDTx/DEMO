using DTx.Base.Common.AuthHttpClient;
using DTx.Base.Common.Misc;
using Microsoft.Extensions.Configuration;

namespace R2UT.IoT.Ingestor.Configs
{
    internal static class ConfigurationExtensions
    {

        public static string GetBaseUrl(this IConfiguration configuration)
        {
            return configuration.GetSettingsFrom<GlobalConfiguration, string>(x => x.BaseUrl)!;
        }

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
    }
}