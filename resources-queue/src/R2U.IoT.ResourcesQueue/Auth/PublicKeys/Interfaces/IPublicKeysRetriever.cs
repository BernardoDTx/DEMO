using Microsoft.IdentityModel.Tokens;

namespace R2U.IoT.ResourcesQueue.Auth.PublicKeys.Interfaces;

public interface IPublicKeysRetriever
{
    public IList<SecurityKey> GetPublicKeys(string? baseUrl, string? certsEndpoint);
}