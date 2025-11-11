using DTx.Base.WebApi.Misc;
using System.Security.Claims;
using R2UT.IoT.Manager.Auth.Policies.Handlers;
using R2UT.IoT.Manager.Middlewares.Helpers;
using DTx.Base.Common.LoggingExtensions;

namespace R2UT.IoT.Manager.Middlewares;

public class AuthenticationHandlerMiddleware
(
    RequestDelegate next,
    ILogger<AuthenticationHandlerMiddleware> logger
)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<AuthenticationHandlerMiddleware> _logger = logger;
    private const string _location = $"{nameof(AuthenticationHandlerMiddleware)}.{nameof(InvokeAsync)}";

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.User?.Identity?.IsAuthenticated ?? true)
        {
            await context.WriteJsonResponse(401, "User is not authenticated.");

            return;
        }

        bool isSuperAdminOrMicroservice = HandlerHelpers.IsSuperAdminOrIoTManager(ref context);
        context.Items[IsSuperAdminOrIoTManagerKey] = isSuperAdminOrMicroservice;

        LogRequestInformation(context);

        await _next(context);
    }

    private void LogRequestInformation(HttpContext context)
    {
        var claimsPrincipal = context.User as ClaimsPrincipal;
        var userId = context.GetUserId();
        var preferredUsername = claimsPrincipal.FindFirstValue("preferred_username");
        var azp = claimsPrincipal.FindFirstValue("azp");
        var sessionId = claimsPrincipal.FindFirstValue("sid");

        _logger.LogInformationWithDynamicContext($"{_location}, Request made by: Id =>'{userId}', preferred_username => '{preferredUsername}', client => '{azp}', sessionId => '{sessionId}'", new
        {
            userId,
            preferredUsername,
            azp,
            sessionId
        });
    }
}