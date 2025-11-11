using Microsoft.AspNetCore.Authorization;

namespace R2U.IoT.ResourcesQueue.Auth.Policies.Requirements;

public class OnlyMicroServicesAndSuperAdminRequirement : IAuthorizationRequirement
{
}
