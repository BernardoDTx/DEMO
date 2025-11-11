using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using R2UT.IoT.Manager.Entities.Common;

namespace R2UT.IoT.Manager.Entities.Handlers;

public class BatchCommandHandler
(
    ILogger<BatchCommandHandler> logger,
    IHttpContextAccessor httpContextAccessor
)
    : CommandsHandler
(
    logger,
    httpContextAccessor
)
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        => await HandleMultipleCommandsAsync<CommandRequestList>(request, token);
}
