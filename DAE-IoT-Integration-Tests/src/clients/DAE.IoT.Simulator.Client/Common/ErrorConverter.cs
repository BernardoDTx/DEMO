using DTx.Base.Common.ErrorHandler;
using Microsoft.AspNetCore.Mvc;

namespace DAE.IoT.Simulator.Client.Common;

public class ErrorConverter
{
    public static ErrorType ConvertStatusToErrorType(int errorStatus) {
        switch (errorStatus) {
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

    public static Error ConvertJsonToError(ProblemDetails problemDetails, string code)
    {
        try
        {
            int status = problemDetails.Status!.Value;
            ErrorType errorType = ConvertStatusToErrorType(status);
            string description = problemDetails.Title!;

            return ErrorHelpers.GetError(errorType, description, code);
        }
        catch (Exception)
        {
            return default;
        }
    }
}
 