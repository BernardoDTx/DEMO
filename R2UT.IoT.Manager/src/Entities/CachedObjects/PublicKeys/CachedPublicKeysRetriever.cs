using LazyCache;
using Microsoft.IdentityModel.Tokens;
using R2UT.IoT.Manager.Entities.CachedObjects.PublicKeys.Interfaces;

namespace R2UT.IoT.Manager.Entities.CachedObjects.PublicKeys;

public sealed class CachedPublicKeysRetriever(PublicKeysRetriever publicKeysRetriever, IAppCache appCache) : IPublicKeysRetriever
{
    private readonly PublicKeysRetriever _publicKeysRetriever = publicKeysRetriever;
    private readonly IAppCache _appCache = appCache;

    public IList<SecurityKey> GetPublicKeys(string? baseUrl, string? certsEndpoint)
    {
        return _appCache.GetOrAdd(
            $"{baseUrl}/{certsEndpoint}",
            entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(4);
                return _publicKeysRetriever.GetPublicKeys(baseUrl, certsEndpoint);
            });
    }
}