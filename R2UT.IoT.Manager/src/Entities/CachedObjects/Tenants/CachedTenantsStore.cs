using LazyCache;
using DTx.Base.Common.OperationResultBase;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants.Interfaces;

namespace R2UT.IoT.Manager.Entities.CachedObjects.Tenants;

public class CachedTenantsStore(TenantsStore tenantStore, IAppCache appCache) : ITenantsStore
{
    private readonly TenantsStore _tenantStore = tenantStore;
    private readonly IAppCache _appCache = appCache;

    public async Task<IOperationResult<Tenant>> GetTenantAsync(Guid tenantId)
    {
        return await _appCache.GetOrAddAsync(
            $"{tenantId}",
            () => _tenantStore.GetTenantAsync(tenantId),
            TimeSpan.FromHours(4));
    }
}