using System.Net;
using DAE.Authentication.Client.CheckPermissions;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using Newtonsoft.Json;

namespace R2UT.IoT.Manager.Entities.Handlers.Common;

public abstract class CommandsHandler
(
    ILogger logger,
    IHttpContextAccessor httpContextAccessor
)
    : BaseHandler
(
    logger,
    httpContextAccessor
)
{
    protected async Task<HttpResponseMessage> HandleMultipleCommandsAsync<TCommandType>(HttpRequestMessage request, CancellationToken token)
    {
        TCommandType? commandsRequest = await ExtractCommandsFromHttpRequestAndSaveInContextAsync<TCommandType>(request, token);

        if (commandsRequest == null)
            return Error(HttpStatusCode.BadRequest, InvalidRequestMessageKey);

        if (!CheckIfSuperAdminOrIoTManager())
            GetBranchDevicePermissionUri();

        SaveToContextIfNotNull(CommandsHandlerTypeKey, typeof(TCommandType) == typeof(BulkCommandRequestBody) 
            ? CommandsHandlerType.BulkCommandHandler
            : CommandsHandlerType.BatchCommandHandler);

        return await base.SendAsync(request, token);
    }

    private async Task<TCommandType?> ExtractCommandsFromHttpRequestAndSaveInContextAsync<TCommandType>(HttpRequestMessage request, CancellationToken token)
    {
        string? commandsRequestStr = await request.Content?.ReadAsStringAsync(token);
        TCommandType? commandsRequest = JsonConvert.DeserializeObject<TCommandType>(commandsRequestStr);

        SaveToContextIfNotNull(ExtractedCommandsKey, commandsRequest);

        return commandsRequest;
    }

    private void GetBranchDevicePermissionUri()
    {
        var currentTenant = GetCurrentTenant();
        var permissionFormat = BranchDeviceKey;

        PermissionRequest permission = new PermissionRequest(currentTenant.Id.ToString() + HashtagKey + DevicesDotCommandsScopeKey, permissionFormat);

        SaveToContextIfNotNull(PermissionsKey, permission);
    }
}
