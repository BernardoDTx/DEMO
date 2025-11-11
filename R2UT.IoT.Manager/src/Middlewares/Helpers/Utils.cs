using System.Text;
using System.Text.Json;
using DTx.Base.Common.Misc;
using DTx.Base.WebApi.Misc;
using Microsoft.AspNetCore.Mvc;
using DTx.Base.Common.ErrorHandler;
using DTx.Base.Common.LoggingExtensions;

namespace R2UT.IoT.Manager.Middlewares.Helpers;

public static class Utils
{
    public static StringContent GenerateStringContentWithProblemDetails(this IHttpContextAccessor httpContextAccessor, int statusCode, string problem)
    {
        ProblemDetails problemDetails = GenerateProblemDetails(httpContextAccessor.HttpContext, statusCode, problem);

        var jsonProblemDetails = JsonSerializer.Serialize(problemDetails);

        return new StringContent(jsonProblemDetails, Encoding.UTF8, JsonContentTypeKey);
    }

    public static ProblemDetails GenerateProblemDetails(this HttpContext httpContext, int statusCode, string problem)
    {
        return httpContext!.RequestServices
            .GetRequiredService<CustomProblemDetailsFactory>()
            .CreateProblemDetails(
                httpContext,
                statusCode,
                problem,
                instance: httpContext.Request.Path
            );
    }

    public static ProblemDetails GenerateProblemDetails(this HttpContext httpContext, List<Error> errors)
    {
        Error? firstError = errors.FirstOrDefault();
        Error firstErrorDetail = firstError ?? InternalServerErrorKey;

        int statusCode = firstErrorDetail.Type switch
        {
            ErrorType.Failure => 400,
            ErrorType.Conflict => 409,
            ErrorType.NotFound => 404,
            ErrorType.Unexpected => 500,
            ErrorType.Validation => 400,
            ErrorType.Unauthorized => 401,
            ErrorType.Forbidden => 403,
            _ => 500
        };

        LoggerProvider.GetLogger<BaseHandler>()
            .LogError($"{nameof(Utils)}.{nameof(GenerateProblemDetails)}- {firstErrorDetail.PrivateDescription.IfIsNullOrEmptyThen(firstErrorDetail.PrivateDescription)}");

        return GenerateProblemDetails(httpContext, statusCode, firstErrorDetail.PublicDescription);
    }
}