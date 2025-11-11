using DTx.Base.WebApi.Misc;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants.Interfaces;

namespace R2UT.IoT.Manager.Middlewares;

public class TenantIdentificationMiddleware
(
    RequestDelegate next,
    ILogger<TenantIdentificationMiddleware> logger
)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<TenantIdentificationMiddleware> _logger = logger;

    private const string _location = $"{nameof(TenantIdentificationMiddleware)}";

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.Value?.StartsWith("/tenants") == false)
        {
            await context.WriteJsonResponse(400, "Invalid Request");
            return;
        }

        var getCurrentTenantUsingRequestContext = context.RequestServices.GetRequiredService<IGetCurrentTenantUsingRequestContext>();
        var currentTenantOpResult = await getCurrentTenantUsingRequestContext.ExecuteAsync();

        if (currentTenantOpResult.IsSuccess)
        {
            await _next(context);
        }
        else
        {
            context.Items["Errors"] = currentTenantOpResult.Errors;

            _logger.LogError($"{_location}.{nameof(InvokeAsync)}: Tenant Not Found.");

            await context.WriteJsonResponse(404, "Tenant Not Found.");
        }
    }
}
