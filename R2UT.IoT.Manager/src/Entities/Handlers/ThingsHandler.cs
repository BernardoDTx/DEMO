using System.Net;
using R2UT.IoT.Manager.Auth.Policies.Handlers;

namespace R2UT.IoT.Manager.Entities.Handlers;

public class ThingsHandler
(
    ILogger<CommonHandler> logger,
    IHttpContextAccessor httpContextAccessor
)
    : BaseHandler
(
    logger,
    httpContextAccessor
)
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        string thingId = GetPlaceholdersFromContext(ThingIdKey);
        var currentTenant = GetCurrentTenant();

        if ((request.Method == HttpMethod.Delete || request.Method == HttpMethod.Put) && !HandlerHelpers.IsSuperAdmin(_httpContextAccessor.HttpContext))
            return Forbidden();

        if (CheckIfSuperAdminOrIoTManager())
            return await ValidateThingIdAndSendAsync(thingId, currentTenant.Alias, request, token);

        var permissionRequest = GetPermission(thingId, currentTenant.Alias);
        var userHasPermissionsToHandle = await CheckUserPermissionsAsync(permissionRequest.Item1, new List<string> { permissionRequest.Item2 });

        return !userHasPermissionsToHandle.Result!.Decision
            ? Forbidden()
            : await ValidateThingIdAndSendAsync(thingId, currentTenant.Alias, request, token);
    }

    private async Task<HttpResponseMessage> ValidateThingIdAndSendAsync(string thingId, string tenantAlias, HttpRequestMessage request, CancellationToken token)
    {
        if (!thingId.StartsWith(tenantAlias + ThingSeparatorKey))
        {
            _logger.LogWarning($"The thingId {thingId} does not start with the current tenant alias {tenantAlias}");

            return Error(HttpStatusCode.BadRequest, "Invalid thingId.");
        }

        return await base.SendAsync(request, token);
    }

    //returns {tenantAlias}/{thingId}/#devices.read/write
    private Tuple<string,string> GetPermission(string thingId, string tenantAlias)
    {
        var scope = DeviceResourceTypeKey + DotKey + (
            _httpContextAccessor.HttpContext.Request.Method switch
            {
                HttpMethodGETKey => ReadKey,
                HttpMethodPATCHKey => UpdateKey,
                _ => WriteKey
            });

        var Permission = new Tuple<string,string>(tenantAlias + SlashKey + thingId, scope);

        return Permission;
    }
}