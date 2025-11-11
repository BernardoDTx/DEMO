namespace R2UT.IoT.Manager.Entities.Handlers;

public class FieldsRestrictHandler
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
        ValidateIfFieldsShouldBeRestrictedAndUpdateUri(request);

        return await base.SendAsync(request, token);
    }

    private void ValidateIfFieldsShouldBeRestrictedAndUpdateUri(HttpRequestMessage request)
    {
        if (request.Method != HttpMethod.Get)
        {
            return;
        }

        var query = _httpContextAccessor.HttpContext!.Request.Query;
        var isSuperAdminOrIoTManager = CheckIfSuperAdminOrIoTManager();
        var fieldsExpression = FieldsValidator.ValidateRequestFields(query, isSuperAdminOrIoTManager);

        if (string.IsNullOrEmpty(fieldsExpression))
        {
            return;
        }

        request.RequestUri = new UriBuilder(request.RequestUri) 
        {
            Query = $"{FieldsParameter}={fieldsExpression}"
        }.Uri;
    }
}