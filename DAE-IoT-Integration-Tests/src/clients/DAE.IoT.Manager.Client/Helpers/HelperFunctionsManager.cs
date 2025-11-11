using System.Net.Http.Json;
using DTx.Base.Common.ErrorHandler;
using DTx.Base.Common.LoggingExtensions;
using DTx.Base.Common.Misc;
using DTx.Base.Common.OperationResultBase;
using Microsoft.Extensions.Logging;

namespace DAE.IoT.Manager.Client.Helpers;

public static class HelperFunctionsManager
{
    private static Error ConvertManagerErrorToError(ManagerError managerError)
    {
        return ErrorHelpers.GetError(
            ConvertStatusToErrorType(managerError.status),
            managerError.title);
    }

    private static ErrorType ConvertStatusToErrorType(int errorStatus)
    {
        switch (errorStatus)
        {
            case 400:
                return ErrorType.Failure;
            case 401:
                return ErrorType.Unauthorized;
            case 403:
                return ErrorType.Forbidden;
            case 404:
                return ErrorType.NotFound;
            case 409:
                return ErrorType.Conflict;
            default:
                return ErrorType.Failure;
        }
    }

    public static async Task<Error> GetManagerErrorAsync(HttpResponseMessage response)
    {
        var managerError = await response.Content.ReadFromJsonAsync<ManagerError>();

        Error error = ConvertManagerErrorToError(managerError!);

        var logger = LoggerProvider
            .GetILoggerProvider(null)
            .CreateLogger(nameof(HelperFunctionsManager));

        logger.LogError($"{nameof(HelperFunctionsManager)}.{nameof(GetManagerErrorAsync)}: Error {error.Type} - {error.PrivateDescription.IfIsNullOrEmptyThen(error.PublicDescription)}");

        return error;
    }

    public static async Task<Error> GetErrorStringAsync(HttpResponseMessage response)
    {
        var dittoError = await response.Content.ReadAsStringAsync();

        Error error = ErrorHelpers.GetError(
            ErrorType.Failure,
            dittoError,
            "Error");

        return error;
    }

    public static async Task GetDetailError(IVoidOperationResult opResult, HttpResponseMessage response)
    {
        var problemDetails = await response.Content.ReadFromJsonAsync<Microsoft.AspNetCore.Mvc.ProblemDetails>();

        opResult.AddErrorsFrom(problemDetails);
    }

    public static async Task GetDetailError<T>(IOperationResult<T> opResult, HttpResponseMessage response)
    {
        var problemDetails = await response.Content.ReadFromJsonAsync<Microsoft.AspNetCore.Mvc.ProblemDetails>();

        opResult.AddErrorsFrom(problemDetails);
    }
}