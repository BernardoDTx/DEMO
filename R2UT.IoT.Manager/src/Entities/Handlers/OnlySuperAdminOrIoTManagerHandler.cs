namespace R2UT.IoT.Manager.Entities.Handlers;

public class OnlySuperAdminOrIoTManagerHandler
(
    ILogger<OnlySuperAdminOrIoTManagerHandler> logger,
    IHttpContextAccessor httpContextAccessor
)
    : BaseHandler(logger, httpContextAccessor)
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        => CheckIfSuperAdminOrIoTManager()
            ? await base.SendAsync(request, token)
            : Forbidden();
}
