using System.Net.Http.Headers;
using DAE.Authentication.Common.Interfaces;

namespace R2UT.IoT.Manager.Auth;

public class UserBearerTokenHandler
(
    IGetUserBearerToken accessTokenAccessor,
    HttpMessageHandler httpMessageHandler
)
    : DelegatingHandler(httpMessageHandler)
{
    private readonly IGetUserBearerToken _accessTokenAccessor = accessTokenAccessor;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string token = (await _accessTokenAccessor.GetUserBearerTokenAsync()).Result ?? string.Empty;
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Split(' ').ElementAtOrDefault(1));

        return await base.SendAsync(request, cancellationToken);
    }
}