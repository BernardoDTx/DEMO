using DTx.Base.Common.OperationResultBase;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants.Interfaces;
using static R2UT.IoT.Manager.Constants.SecretKeys;
using R2UT.IoT.Manager.Entities.CachedObjects.Ditto.Interfaces;

namespace R2UT.IoT.Manager.Entities.CachedObjects.Ditto;

public class GetDittoSettings
(
    IDittoSettingsStore secretsStore,
    IGetCurrentTenantUsingRequestContext currentTenantUsingRequestContext
)
    : IGetDittoSettings
{
    private readonly IDittoSettingsStore _secretsStore = secretsStore;
    private readonly IGetCurrentTenantUsingRequestContext _currentTenantUsingRequestContext = currentTenantUsingRequestContext;

    public IOperationResult<DittoSettings> Execute() =>
        ExecuteAsync()
        .GetAwaiter()
        .GetResult();

    public async Task<IOperationResult<DittoSettings>> ExecuteAsync()
    {
        var opResult = new OperationResult<DittoSettings>();

        var tenantOpResult = await _currentTenantUsingRequestContext.ExecuteAsync();

        if (tenantOpResult.Result is Tenant tenant)
        {
            var getJwtSettingsOpResult = await _secretsStore.GetDittoSettingsAsync(
                DittoSettingsKeys.Key,
                DittoSettingsKeys.GetPath(tenant.Id));

            return opResult.AddErrorsOrSetSuccessValueFrom(getJwtSettingsOpResult);
        }

        return opResult.AddNotFoundError($"{nameof(GetDittoSettings)}.{nameof(ExecuteAsync)}", "DittoSettings Not Found");
    }
}