using DTx.Base.Common.LoggingExtensions;
using DTx.Base.Common.Misc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using R2UT.IoT.Manager.Entities.CachedObjects.PublicKeys.Interfaces;

namespace R2UT.IoT.Manager.Entities.CachedObjects.PublicKeys;
public sealed class PublicKeysRetriever : IPublicKeysRetriever
{
    private static readonly object Instancelock = new object();

    private static PublicKeysRetriever _instance = null;

    private readonly HttpClient _httpClient;
    private readonly ILogger<PublicKeysRetriever> _logger;
    private const string _location = nameof(PublicKeysRetriever);

    private PublicKeysRetriever()
    {
        _httpClient = new HttpClient();
        _logger = LoggerProvider.GetLogger<PublicKeysRetriever>();
    }

    public static PublicKeysRetriever Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (Instancelock)
                {
                    _instance ??= new();
                }
            }

            return _instance;
        }
    }

    public IList<SecurityKey> GetPublicKeys(string? baseUrl, string? certsEndpoint)
    {
        const string methodLocation = $"{_location}.{nameof(GetPublicKeys)}";
        string publicKeyUrl = $"{baseUrl}{certsEndpoint}";

        if (publicKeyUrl.IsNullOrEmpty())
        {
            _logger.LogWarning($"{methodLocation}: Base URL or certs endpoint is null or empty. Cannot retrieve public keys.");

            return [];
        }

        _logger.LogInformation($"{methodLocation}: Retrieving public keys from {publicKeyUrl}.");

        var publicKeyJson = _httpClient.GetStringAsync(publicKeyUrl)
            .GetAwaiter()
            .GetResult();

        if (JsonConvert.DeserializeObject<JsonWebKeySet>(publicKeyJson) is JsonWebKeySet jsonWebKeySet)
        {
            var securityKeys = jsonWebKeySet.GetSigningKeys();

            _logger.LogInformation($"{methodLocation}: Retrieved {securityKeys.Count} public keys.");

            return securityKeys;
        }

        _logger.LogWarning($"{methodLocation}: Failed to retrieve public keys from {publicKeyUrl}. Response: {publicKeyJson}.");

        return [];
    }
}
