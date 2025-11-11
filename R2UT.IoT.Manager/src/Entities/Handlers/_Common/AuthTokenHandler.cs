using DAE.Authentication.Common.Interfaces;
using DTx.Base.Common.AuthHttpClient;
using R2UT.IoT.Manager.Configs;
using System.Net.Http.Headers;

namespace R2UT.IoT.Manager.Entities.Handlers.Common;

public class AuthTokenHandler
(
    ILogger<AuthTokenHandler> logger,
    IHttpContextAccessor httpContextAccessor,
    IConfiguration configuration
)
    : BaseHandler
(
    logger,
    httpContextAccessor
)
{
    private readonly TokenConfiguration tokenConfiguration = configuration.GetIoTManagerTokenConfiguration();

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        if (CheckIfSuperAdminOrIoTManager())
        {
            var userToken = _httpContextAccessor.HttpContext.Request.Headers.Authorization.ToString();
            request.Headers.Authorization = new AuthenticationHeaderValue(Scheme, userToken.Replace(Scheme + " ", string.Empty));
        }
        else
        {
            var iotManagerToken = await BearerTokenStore.GetBearerTokenAsync(tokenConfiguration);

            request.Headers.Authorization = new AuthenticationHeaderValue(Scheme, iotManagerToken);
        }

        return await base.SendAsync(request, token);
    }
}