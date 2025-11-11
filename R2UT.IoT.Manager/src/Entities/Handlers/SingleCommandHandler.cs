using System.Net;
using DAE.Authentication.Client.CheckPermissions;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using Newtonsoft.Json;

namespace R2UT.IoT.Manager.Entities.Handlers;

public class SingleCommandHandler
(
    ILogger<SingleCommandHandler> logger,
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
        var thingId = GetPlaceholdersFromContext(ThingIdKey);
        SingleCommandRequestBody? command = await ExtractCommandFromHttpRequestAsync(request, token);

        if (command == null)
            return Error(HttpStatusCode.BadRequest, InvalidRequestMessageKey);

        SaveToContextIfNotNull(ExtractedCommandsKey, new CommandRequestList(
        [
            new CommandRequestBody(thingId, command.Name, command.MetricId, command.Value)
        ]));

        if (!CheckIfSuperAdminOrIoTManager())
            SavePermissionsInContext(thingId);

        SaveToContextIfNotNull(CommandsHandlerTypeKey, CommandsHandlerType.SingleCommandHandler);

        return await base.SendAsync(request, token);
    }

    private async Task<SingleCommandRequestBody?> ExtractCommandFromHttpRequestAsync(HttpRequestMessage request, CancellationToken token)
    {
        var content = await request.Content?.ReadAsStringAsync(token);
        SingleCommandRequestBody? commandsRequest = JsonConvert.DeserializeObject<SingleCommandRequestBody>(content);

        return commandsRequest;
    }

    private void SavePermissionsInContext(string thingId)
    {
        string tenantAlias = GetCurrentTenant().Alias;
        PermissionRequest permission = new PermissionRequest(tenantAlias + SlashKey + thingId + HashtagKey + DevicesDotCommandsScopeKey, UriKey);

        SaveToContextIfNotNull(PermissionsKey, permission);
    }
}
