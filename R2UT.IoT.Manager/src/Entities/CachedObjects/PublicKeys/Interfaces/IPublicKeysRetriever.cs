using Microsoft.IdentityModel.Tokens;

namespace R2UT.IoT.Manager.Entities.CachedObjects.PublicKeys.Interfaces;

public interface IPublicKeysRetriever
{
    public IList<SecurityKey> GetPublicKeys(string? baseUrl, string? certsEndpoint);
}