using System.Net;
using System.Text;
using System.Text.Json;
using DTx.Base.WebApi.Misc;
using DTx.Base.Common.Misc;
using Microsoft.AspNetCore.Mvc;
using DAE.IoT.Ditto.Client.Helpers;
using DTx.Base.Common.ErrorHandler;
using R2UT.IoT.Manager.Entities.Common;
using DTx.Base.Common.OperationResultBase;
using R2UT.IoT.Manager.Middlewares.Helpers;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.Authentication.Client.CheckPermissions;
using R2UT.IoT.Manager.Entities.CachedObjects.Ditto;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants;
using R2UT.IoT.Manager.Entities.CachedObjects.InfluxDB;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using R2UT.IoT.Manager.Entities.CachedObjects.Ditto.Interfaces;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants.Interfaces;
using R2UT.IoT.Manager.Entities.CachedObjects.InfluxDB.Interfaces;
using System.Web;
using FluentValidation;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;

namespace R2UT.IoT.Manager.Entities.Handlers.Common;

public abstract class BaseHandler
(
    ILogger logger,
    IHttpContextAccessor httpContextAccessor
)
    : DelegatingHandler(new HttpClientHandler())
{
    protected readonly ILogger _logger = logger;

    protected readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    protected bool CheckIfSuperAdminOrIoTManager() => 
        _httpContextAccessor.HttpContext == null
            ? false
            : GetFromContext<bool>(IsSuperAdminOrIoTManagerKey);

    protected void SaveToContextIfNotNull(string key, object value)
    {
        if (value == null)
            return;

        _httpContextAccessor.HttpContext.Items[key] = value;
    }

    protected T GetFromContext<T>(string key) =>
       (T)_httpContextAccessor.HttpContext.Items[key];

    protected string GetPlaceholdersFromContext(string key)
    {
        if (_httpContextAccessor.HttpContext?.Items.TryGetValue(TemplatePlaceholderNameAndValuesKey, out dynamic value) == true)
        {
            try
            {
                foreach (dynamic i in value)
                {
                    if (i.Name == $"{{{key}}}")
                        return HttpUtility.UrlDecode(i.Value);
                }
            }
            catch
            {
                return null;
            }
        }

        return null;
    }

    protected async Task<HttpResponseMessage> HandleDittoErrorResponseAsync(HttpResponseMessage response, CancellationToken token)
    {
        var dittoError = await response.Content.ReadFromJsonAsync<DittoError>(token);

        if (dittoError == null)
        {
            var contentStr = await response.Content.ReadAsStringAsync(token);

            _logger.LogError($"{nameof(BaseHandler)} - Ditto error response is null. Content: {contentStr}");

            return Error((HttpStatusCode)response.StatusCode, SomethingWentWrongKey, contentStr);
        }

        return Error((HttpStatusCode)dittoError.status, dittoError.message, dittoError.description);
    }

    protected string GetValueFromQueryParameter(string key) =>
        _httpContextAccessor.HttpContext!.Request.Query[key].ToString();

    protected T GetRequiredService<T>() =>
        _httpContextAccessor.HttpContext.RequestServices.GetRequiredService<T>();

    protected async Task<IInfluxDBService> GetInfluxDBServiceAsync() =>
        await InfluxDBServiceProvider.GetInfluxDBServiceClientAsync(
            GetRequiredService<IGetCurrentTenantUsingRequestContext>(),
            GetRequiredService<IGetInfluxDBSettings>(),
            GetRequiredService<IHttpClientFactory>(),
            GetRequiredService<IValidator<InfluxHistoryParams>>(),
            GetRequiredService<IValidator<InfluxAggregatedParams>>(),
            GetRequiredService<IValidator<InfluxDataAggregationParams>>());

    protected async Task<IDittoClient<DittoProxy>> GetDittoServiceAsync() =>
        await DittoServiceProvider.GetDittoServiceClientAsync(
            GetRequiredService<IGetCurrentTenantUsingRequestContext>(),
            GetRequiredService<IGetDittoSettings>(),
            GetRequiredService<IHttpClientFactory>());

    protected HttpResponseMessage Ok<T>(T value)
    {
        StringContent content = CreateJsonContent(value);

        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = content
        };
    }

    protected HttpResponseMessage Accepted()
        => new HttpResponseMessage(HttpStatusCode.Accepted);

    protected HttpResponseMessage InternalServerError()
        => Error(HttpStatusCode.InternalServerError, InternalServerErrorKey);

    protected HttpResponseMessage Forbidden()
        => Error(HttpStatusCode.Forbidden, AccessForbiddenMessageKey);

    protected StringContent CreateJsonContent<T>(T value)
    {
        var jsonProblemDetails = JsonSerializer.Serialize(value);

        var content = new StringContent(jsonProblemDetails, Encoding.UTF8, JsonContentTypeKey);

        return content;
    }

    protected HttpResponseMessage Error(HttpStatusCode statusCode, string message, string privateMessage = null, string location = null)
    {
        _logger.LogError($"{nameof(BaseHandler)} - {privateMessage.IfIsNullOrEmptyThen(message)}");

        return new HttpResponseMessage(statusCode)
        {
            Content = _httpContextAccessor
            .GenerateStringContentWithProblemDetails((int)statusCode, message)
        };
    }

    protected HttpResponseMessage Error(List<Error> errors)
    {
        ProblemDetails problemDetails = _httpContextAccessor.HttpContext.GenerateProblemDetails(errors);

        return new HttpResponseMessage((HttpStatusCode)problemDetails.Status)
        {
            Content = CreateJsonContent(problemDetails)
        };
    }

    protected HttpResponseMessage EvaluateOperationResult<T>(IOperationResult<T> operationResult) =>
        operationResult.IsSuccess
        ? Ok(operationResult.Result)
        : Error(operationResult.Errors);

    protected HttpResponseMessage EvaluateOperationResult(IVoidOperationResult operationResult) =>
        operationResult.IsSuccess
        ? new HttpResponseMessage(HttpStatusCode.NoContent)
        : Error(operationResult.Errors);

    protected Tenant GetCurrentTenant() =>
        GetRequiredService<IGetCurrentTenantUsingRequestContext>()
        .Execute()
        .Result!;

    protected async Task<IOperationResult<PermissionResult>> CheckUserPermissionsByUriAsync(string uri, List<string> scopes)
    {
        _logger.LogInformation($"{nameof(BaseHandler)}.{nameof(CheckUserPermissionsByUriAsync)} - Checking user permissions for {uri}.");

        var permissionManager = GetRequiredService<ICheckUserPermissionManager<AuthServerProvider>>();
        IOperationResult<PermissionResult> userHasPermissionsToHandle = await permissionManager.CheckPermissionsByUriAndScopeAsync<PermissionResult>(uri, scopes);

        return userHasPermissionsToHandle;
    }

    protected async Task<IOperationResult<DecisionResult>> CheckUserPermissionsAsync(string uri, List<string> scopes)
    {
        _logger.LogInformation($"{nameof(BaseHandler)}.{nameof(CheckUserPermissionsByUriAsync)} - Checking user permissions for {uri}.");

        var permissionManager = GetRequiredService<ICheckUserPermissionManager<AuthServerProvider>>();

        return await permissionManager.CheckPermissionsByUriAndScopeAsync<DecisionResult>(uri, scopes);
    }

    protected async Task<IOperationResult<PermissionResult>> CheckUserPermissionsByBranchAsync(string? resourceId, List<string> scopes, string? resourceType = null)
    {
        _logger.LogInformation($"{nameof(BaseHandler)}.{nameof(CheckUserPermissionsByBranchAsync)} - Checking user permissions for {resourceId}.");

        IOperationResult<PermissionResult> userPermissionResult = await GetRequiredService<ICheckUserPermissionManager<AuthServerProvider>>()
            .CheckPermissionsInBranchAsync<PermissionResult>(resourceId, scopes, resourceType);

        return userPermissionResult;
    }

    protected async Task<IOperationResult<PermissionResult>> GetUserPermissionsByResourceIdAsync(PermissionRequest permission)
    {
        _logger.LogInformation($"{nameof(BaseHandler)}.{nameof(GetUserPermissionsByResourceIdAsync)} - Checking user permissions for {permission.permission}.");

        IOperationResult<PermissionResult> userPermissionResult = await GetRequiredService<ICheckUserPermissionManager<AuthServerProvider>>()
            .SingleCheckPermissionAsync<PermissionResult>(permission);

        return userPermissionResult;
    }
}