namespace R2U.IoT.ResourcesQueue.Auth.Policies.Handlers;

public static class HandlerHelpers
{
    public static bool IsSuperAdminOrMicroservice(ref readonly HttpContext context)
    {
        if(IsMicroservice(context)) return true;

        var realm_access = context.User.Claims.FirstOrDefault(
                c => c.Type == "realm_access");

        return realm_access?.Value.Contains("\"superadmin\"") ?? false;
    }

    public static bool IsMicroservice(ref readonly HttpContext context)
    {
        if ((!context.User.Identity?.IsAuthenticated) ?? true) return false;

        var azp = context.User.Claims.FirstOrDefault(x => x.Type == "azp")?.Value;
        var preferredUsername = context.User.Claims.FirstOrDefault(x => x.Type == "preferred_username")?.Value;

        if (azp is not null && preferredUsername is not null)
        {
            if (preferredUsername.Equals("service-account-" + azp, StringComparison.InvariantCultureIgnoreCase))
                return true;
        }

        return false;
    }
}