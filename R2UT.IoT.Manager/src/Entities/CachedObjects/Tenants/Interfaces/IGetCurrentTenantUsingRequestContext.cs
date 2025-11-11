using DTx.Base.Common.OperationResultBase;

namespace R2UT.IoT.Manager.Entities.CachedObjects.Tenants.Interfaces;

public interface IGetCurrentTenantUsingRequestContext
{
    IOperationResult<Tenant> Execute();

    Task<IOperationResult<Tenant>> ExecuteAsync();
}