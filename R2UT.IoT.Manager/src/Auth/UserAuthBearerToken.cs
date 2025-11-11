using DAE.Authentication.Common.Interfaces;
using DTx.Base.Common.OperationResultBase;

namespace R2UT.IoT.Manager.Auth;

public class UserAuthBearerToken(IHttpContextAccessor contextAccessor) : IGetUserBearerToken
{
    private readonly IHttpContextAccessor _contextAccessor = contextAccessor;

    public async Task<IOperationResult<string>> GetUserBearerTokenAsync()
    {
        string? token = _contextAccessor.HttpContext?.Request.Headers.Authorization.ToString();

        return new OperationResult<string>(string.IsNullOrEmpty(token) ? "Bearer " : token);
    }
}