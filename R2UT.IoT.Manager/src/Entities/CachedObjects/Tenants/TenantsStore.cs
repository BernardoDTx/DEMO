using DTx.Base.Common.ErrorHandler;
using Microsoft.Extensions.Options;
using DTx.Base.Common.OperationResultBase;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants.Interfaces;
using R2UT.IoT.Manager.Constants;
using R2UT.IoT.Manager.Entities.Common;

namespace R2UT.IoT.Manager.Entities.CachedObjects.Tenants;

public class TenantsStore(IHttpClientFactory httpClientFactory, ILogger<TenantsStore> logger, IOptions<TenantManagerSettings> options) : ITenantsStore
{
    private readonly TenantManagerSettings TenantSettings = options.Value;

    public async Task<IOperationResult<Tenant>> GetTenantAsync(Guid tenantId)
    {
        var tenantManagementHttpClient = httpClientFactory.CreateClient(HttpClients.TenantManager);

        var opResult = new OperationResult<Tenant>();

        try
        {
            if (tenantManagementHttpClient is null)
            {
                return opResult.AddError(Error.Unexpected($"{nameof(TenantsStore)}.{nameof(GetTenantAsync)}", "HttpClient Not Found"));
            }

            var endpoint = string.Format(TenantSettings.GetTenantById, tenantId);

            var tenant = await tenantManagementHttpClient.GetFromJsonAsync<Tenant>(endpoint);

            if (tenant == null)
            {
                return opResult.AddNotFoundError($"{nameof(TenantsStore)}.{nameof(GetTenantAsync)}", "Tenant Not Found");
            }

            return opResult.SetValue(tenant);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, $"{nameof(TenantsStore)}.{nameof(GetTenantAsync)}: {ex.Message}.");
        }

        return opResult.AddNotFoundError($"{nameof(TenantsStore)}.{nameof(GetTenantAsync)}", "Tenant Not Found");
    }
}