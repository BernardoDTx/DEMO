using System.Net.Http.Json;
using DTx.Base.Common.ErrorHandler;
using DTx.Base.Common.LoggingExtensions;
using DTx.Base.Common.Misc;
using DTx.Base.Common.OperationResultBase;
using Microsoft.Extensions.Logging;

namespace DAE.IoT.Ditto.Client.Helpers;

public static class HelperFunctions
{
    private static Error ConvertDittoErrorToError(DittoError dittoError)
    {
        return ErrorHelpers.GetError(
            ConvertStatusToErrorType(dittoError.status),
            dittoError.message,
            dittoError.error);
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

    public static async Task<Error> GetErrorAsync(HttpResponseMessage response)
    {
        var dittoError = await response.Content.ReadFromJsonAsync<DittoError>();

        Error error = ConvertDittoErrorToError(dittoError!);

        var logger = LoggerProvider
            .GetILoggerProvider(null)
            .CreateLogger(nameof(HelperFunctions));

        logger.LogError($"{nameof(HelperFunctions)}.{nameof(GetErrorAsync)}: Error {error.Type} - {error.PrivateDescription.IfIsNullOrEmptyThen(error.PublicDescription)}");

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