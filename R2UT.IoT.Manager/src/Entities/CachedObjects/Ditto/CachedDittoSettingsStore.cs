using LazyCache;
using DTx.Base.Common.OperationResultBase;
using R2UT.IoT.Manager.Entities.CachedObjects.Ditto.Interfaces;

namespace R2UT.IoT.Manager.Entities.CachedObjects.Ditto;

public class CachedDittoSettingsStore(DittoSettingsStore jwtSecretsStore, IAppCache appCache) : IDittoSettingsStore
{
    private readonly DittoSettingsStore jwtSecretsStore = jwtSecretsStore;
    private readonly IAppCache _appCache = appCache;

    public async Task<IOperationResult<DittoSettings>> GetDittoSettingsAsync(string key, string path)
    {
        return await _appCache.GetOrAddAsync(
            $"{path}/{key}",
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(4);
                return await jwtSecretsStore.GetDittoSettingsAsync(key, path);
            });
    }
}
