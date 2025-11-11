using DAE.IoT.RulesEngine.WebApi.Entities.TenantSelection;
using DTx.Base.Common.ErrorHandler;
using DTx.Base.Common.OperationResultBase;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants.Interfaces;

namespace R2UT.IoT.Manager.Entities.CachedObjects.Tenants;

public sealed class GetCurrentTenant(
    IHttpContextAccessor httpContextAccessor,
    ITenantsStore tenantsStore,
    ILogger<GetCurrentTenant> logger
)
    : IGetCurrentTenantUsingRequestContext
{
    private readonly IHttpContextAccessor _acessor = httpContextAccessor;
    private readonly ITenantsStore _tenantsStore = tenantsStore;
    private static Tenant? _currentRequestTenant = null;

    public IOperationResult<Tenant> Execute()
     => ExecuteAsync()
        .GetAwaiter()
        .GetResult();


    public async Task<IOperationResult<Tenant>> ExecuteAsync()
    {
        var result = new OperationResult<Tenant>();

        try
        {
            // Case 1: No HTTP context, rely on cached tenant
            if (_acessor.HttpContext == null)
            {
                if (_currentRequestTenant != null)
                {
                    logger.LogInformation($"{nameof(GetCurrentTenant)}.{nameof(ExecuteAsync)}: Using cached tenant for request.");

                    return result.SetValue(_currentRequestTenant);
                }

                logger.LogError($"{nameof(GetCurrentTenant)}.{nameof(ExecuteAsync)}: No HTTP context available and no cached tenant found.");

                return result.AddError(Error.NotFound(
                    $"{nameof(GetCurrentTenant)}.{nameof(ExecuteAsync)}",
                    "No HTTP context available and no cached tenant found."));
            }

            // Case 2: Check if tenant is already in HttpContext.Items
            if (_acessor.HttpContext.Items.TryGetValue(TenantSelector.CurrentTenant, out var contextTenant) &&
                contextTenant is Tenant tenant)
            {
                logger.LogInformation($"{nameof(GetCurrentTenant)}.{nameof(ExecuteAsync)}: Tenant found in HttpContext.Items.");

                return result.SetValue(tenant);
            }

            // Case 3: Parse tenant ID from request path
            var requestPath = _acessor.HttpContext.Request.Path.Value;
            if (string.IsNullOrEmpty(requestPath))
            {
                logger.LogError($"{nameof(GetCurrentTenant)}.{nameof(ExecuteAsync)}: Request path is empty, cannot extract tenant ID.");

                return result.AddError(Error.NotFound(
                    $"{nameof(GetCurrentTenant)}.{nameof(ExecuteAsync)}",
                    "Request path is empty, cannot extract tenant ID."));
            }

            var pathSegments = requestPath.Split('/');
            if (pathSegments.Length < 3 || !Guid.TryParse(pathSegments[2], out Guid tenantId))
            {
                logger.LogError($"{nameof(GetCurrentTenant)}.{nameof(ExecuteAsync)}: Tenant ID not found in URL path or invalid format. Path: {requestPath}");

                return result.AddError(Error.NotFound(
                    $"{nameof(GetCurrentTenant)}.{nameof(ExecuteAsync)}",
                    "Tenant ID not found in URL path or invalid format."));
            }

            // Retrieve tenant from store
            var findTenantOpResult = await _tenantsStore.GetTenantAsync(tenantId);
            result.AddErrorsOrSetSuccessValueFrom(findTenantOpResult);

            if (result.IsSuccess) // If tenant retrieval was successful, cache it
            {
                logger.LogInformation($"{nameof(GetCurrentTenant)}.{nameof(ExecuteAsync)}: Tenant retrieved successfully. Caching tenant.");

                _currentRequestTenant = result.Result!;
                _acessor.HttpContext.Items[TenantSelector.CurrentTenant] = result.Result;

                return result;
            }

            logger.LogError($"{nameof(GetCurrentTenant)}.{nameof(ExecuteAsync)}: Tenant retrieval failed. Errors: {string.Join(", ", result.Errors.Select(e => e.PublicDescription))}.");

            return result.AddError(Error.NotFound(
                $"{nameof(GetCurrentTenant)}.{nameof(ExecuteAsync)}",
                "Tenant not found in the store."));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, $"{nameof(GetCurrentTenant)}.{nameof(ExecuteAsync)}: {ex.Message}.");


            return result.AddError(Error.Unexpected(
                $"{nameof(GetCurrentTenant)}.{nameof(ExecuteAsync)}",
                "An error occurred while retrieving tenant information."));
        }
    }
}