using System.Security.Claims;

namespace R2UT.IoT.Manager.Middlewares.Helpers;

public static class UserClaimsPrincipalExtensions
{
    public static Guid GetUserId(this HttpContext context) =>
        Guid.Parse(context.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value);
}