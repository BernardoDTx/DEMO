using Newtonsoft.Json;
using Microsoft.IdentityModel.Tokens;
using R2U.IoT.ResourcesQueue.Auth.PublicKeys.Interfaces;

namespace R2U.IoT.ResourcesQueue.Auth.PublicKeys;

//[Add singleton to DI]
public sealed class PublicKeysRetriever : IPublicKeysRetriever
{
    private static readonly object Instancelock = new object();

    // cache the public keys for the lifetime of the application, each key is assigned to a issuer, that is the keycloak url with a implicit realm
    private static PublicKeysRetriever _instance = null;

    private readonly HttpClient _httpClient;

    private PublicKeysRetriever()
    {
        _httpClient = new HttpClient();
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
        if (baseUrl is null)
            return [];

        string publicKeyUrl = $"{baseUrl}{certsEndpoint}";

        // Retrieve the public key from Keycloak
        var publicKeyJson = _httpClient.GetStringAsync(publicKeyUrl).Result;
        //var publicKey = JsonConvert.DeserializeObject<JObject>(publicKeyJson)?["keys"]?[0]?["x5c"]?.First?.ToString();// this is the public key in x509 format

        if (JsonConvert.DeserializeObject<JsonWebKeySet>(publicKeyJson) is JsonWebKeySet jsonWebKeySet)
        {
            var securityKeys = jsonWebKeySet.GetSigningKeys();

            return securityKeys;
        }

        return [];
    }
}