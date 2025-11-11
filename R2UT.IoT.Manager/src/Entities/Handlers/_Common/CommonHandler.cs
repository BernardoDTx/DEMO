using R2UT.IoT.Manager.Entities.CachedObjects.Ditto;
using R2UT.IoT.Manager.Entities.CachedObjects.Ditto.Interfaces;

namespace R2UT.IoT.Manager.Entities.Handlers.Common;

public class CommonHandler(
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
        var dittoSettings = GetRequiredService<IGetDittoSettings>();
        var dittoOpResult = await dittoSettings.ExecuteAsync();

        if (dittoOpResult.HasErrors)
            return Error(dittoOpResult.Errors);

        DittoSettings dittoConf = dittoOpResult.Result;

        var builder = new UriBuilder(request.RequestUri);
        string uri = dittoConf!.BaseUrl;
        var baseUri = new UriBuilder(uri + dittoConf.Prefix + request.RequestUri.LocalPath);
        builder.Host = baseUri.Host;
        builder.Port = baseUri.Port;
        builder.Scheme = baseUri.Scheme;
        request.RequestUri = baseUri.Uri;

        return await base.SendAsync(request, token);
    }
}