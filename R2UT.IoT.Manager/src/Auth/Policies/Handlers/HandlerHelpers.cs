using System.Security.Claims;

namespace R2UT.IoT.Manager.Auth.Policies.Handlers;

public static class HandlerHelpers
{
    public static bool IsSuperAdminOrIoTManager(ref readonly HttpContext context)
    {
        if ((!context.User.Identity?.IsAuthenticated) ?? true) return false;

        var realm_access = context.User.Claims.FirstOrDefault(
                c => c.Type == RealmAccessClaimKey);

        return ExistsRole(realm_access, $"\"{SuperadminRole}\"") || ExistsRole(realm_access, $"\"{IoTManagerUserRole}\"");
    }

    public static bool IsSuperAdmin(ref readonly HttpContext context)
    {
        if ((!context.User.Identity?.IsAuthenticated) ?? true) return false;

        var realm_access = context.User.Claims.FirstOrDefault(
                c => c.Type == RealmAccessClaimKey);

        return ExistsRole(realm_access, $"\"{SuperadminRole}\"");
    }

    private static bool ExistsRole(Claim? realm_access, string role)
    {
        return realm_access?.Value.Contains(role) ?? false;
    }
}