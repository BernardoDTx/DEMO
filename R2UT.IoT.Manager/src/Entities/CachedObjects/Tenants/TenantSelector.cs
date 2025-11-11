using DTx.Base.Common.OperationResultBase;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants.Interfaces;

namespace DAE.IoT.RulesEngine.WebApi.Entities.TenantSelection;

public sealed class TenantSelector(
    IHttpContextAccessor httpContextAccessor,
    IGetCurrentTenantUsingRequestContext getCurrentTenantUsingRequestContext
)
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IGetCurrentTenantUsingRequestContext _getCurrentTenantUsingRequestContext = getCurrentTenantUsingRequestContext;

    private Tenant _tenant = null;

    public const string CurrentTenant = "Current Tenant";

    public Tenant Tenant
    {
        get
        {
            if (_tenant is null)
            {
                var getTenantOpResult = _getCurrentTenantUsingRequestContext.Execute();

                _tenant = getTenantOpResult.Result is not null
                    ? getTenantOpResult.Result
                    : throw new UnauthorizedAccessException();
            }
            return _tenant!;
        }
        set
        { //Important: This can not change the order of the following lines
            _tenant = value;
            _httpContextAccessor.HttpContext!.Items[CurrentTenant] = _tenant;
        }
    }

    public Task<IOperationResult<Tenant>> GetTenantAsync(Guid tenantId)
    {
        throw new NotImplementedException();
    }
}