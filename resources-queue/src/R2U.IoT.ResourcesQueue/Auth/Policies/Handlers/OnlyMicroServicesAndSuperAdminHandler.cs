using Microsoft.AspNetCore.Authorization;
using R2U.IoT.ResourcesQueue.Auth.Policies.Requirements;

namespace R2U.IoT.ResourcesQueue.Auth.Policies.Handlers;

public class OnlyMicroServicesAndSuperAdminHandler(ILogger<OnlyMicroServicesAndSuperAdminHandler> logger)
    : AuthorizationHandler<OnlyMicroServicesAndSuperAdminRequirement>
{
    private readonly ILogger<OnlyMicroServicesAndSuperAdminHandler> _logger = logger;

    private readonly string IS_NOT_SUPER_ADMIN_OR_MICROSERVICE_ERROR = "Permission deny, is not a super admin or microservice.";

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context, OnlyMicroServicesAndSuperAdminRequirement requirement)
    {
        if (context.Resource is not HttpContext httpContext) return;

        if (httpContext.User.Identity?.IsAuthenticated == false)
        {
            context.Fail();

            return;
        }

        if (!HandlerHelpers.IsSuperAdminOrMicroservice(ref httpContext))
        {
            _logger.LogError($"{nameof(OnlyMicroServicesAndSuperAdminHandler)}.{nameof(HandleRequirementAsync)}. {IS_NOT_SUPER_ADMIN_OR_MICROSERVICE_ERROR}");

            context.Fail();

            return;
        }

        context.Succeed(requirement);
    }
}