using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DTx.Base.Common.OperationResultBase;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants.Interfaces;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants;
using static R2UT.IoT.Manager.Constants.SecretKeys;
using R2UT.IoT.Manager.Entities.CachedObjects.InfluxDB.Interfaces;

namespace R2UT.IoT.Manager.Entities.CachedObjects.InfluxDB;

public class GetInfluxDBSettings(IInfluxDBSettingsStore secretsStore, IGetCurrentTenantUsingRequestContext currentTenantUsingRequestContext) : IGetInfluxDBSettings
{
    private readonly IInfluxDBSettingsStore _secretsStore = secretsStore;
    private readonly IGetCurrentTenantUsingRequestContext _currentTenantUsingRequestContext = currentTenantUsingRequestContext;

    public IOperationResult<InfluxDBSettings> Execute() =>
        ExecuteAsync()
        .GetAwaiter()
        .GetResult();

    public async Task<IOperationResult<InfluxDBSettings>> ExecuteAsync()
    {
        var opResult = new OperationResult<InfluxDBSettings>();
        var tenantOpResult = await _currentTenantUsingRequestContext.ExecuteAsync();
        if (tenantOpResult.Result is Tenant tenant)
        {
            var getJwtSettingsOpResult = await _secretsStore.GetInfluxDBSettingsAsync(
                InfluxDBSettingsKeys.Key,
                InfluxDBSettingsKeys.GetPath(tenant.Id));
            return opResult.AddErrorsOrSetSuccessValueFrom(getJwtSettingsOpResult);
        }
        return opResult.AddNotFoundError($"{nameof(GetInfluxDBSettings)}.{nameof(ExecuteAsync)}", "InfluxDBSettings Not Found");
    }
}
