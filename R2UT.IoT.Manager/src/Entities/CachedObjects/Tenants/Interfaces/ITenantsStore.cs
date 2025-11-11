using DTx.Base.Common.OperationResultBase;

namespace R2UT.IoT.Manager.Entities.CachedObjects.Tenants.Interfaces;

public interface ITenantsStore
{
    Task<IOperationResult<Tenant>> GetTenantAsync(Guid tenantId);
}