using DAE.IoT.Integration.Tests.Constants;
using DTx.Base.Common.ErrorHandler;
using DTx.Base.Common.OperationResultBase;

namespace DAE.IoT.Integration.Tests.Entities.Resources;

public static class OperationResultExtensions
{
    public static void ShouldBeNotFoundInManager<T>(this IOperationResult<T>? operationResult)
    {
        Assert.NotNull(operationResult);
        Assert.True(operationResult.HasErrors);
        Assert.Contains(ErrorType.NotFound, operationResult.Errors.Select(x => x.Type));
    }

    public static void ShouldBeNotFoundInManager(this IVoidOperationResult operationResult)
    {
        Assert.NotNull(operationResult);
        Assert.True(operationResult.HasErrors);
        Assert.Contains(ErrorType.NotFound, operationResult.Errors.Select(x => x.Type));
    }

    public static void ShouldBeNotFoundInDitto<T>(this IOperationResult<T>? operationResult)
    {
        Assert.NotNull(operationResult);
        Assert.True(operationResult.HasErrors);
        Assert.Contains(ErrorType.NotFound, operationResult.Errors.Select(x => x.Type));
    }

    public static void ShouldBeAuthenticationProviderUnavailable(this List<Error> errors)
    {
        Assert.NotNull(errors);
        Assert.Contains(ErrorType.Failure, errors.Select(x => x.Type));
        Assert.Contains(ErrorsDescriptions.AuthenticationProviderUnavailable, errors.Select(x => x.PublicDescription));
    }
    
    public static void ShouldBeNotFoundInDitto(this IVoidOperationResult operationResult)
    {
        Assert.NotNull(operationResult);
        Assert.True(operationResult.HasErrors);
        Assert.Contains(ErrorType.NotFound, operationResult.Errors.Select(x => x.Type));
        Assert.Contains(ErrorsCode.NotFoundInDitto, operationResult.Errors.Select(x => x.Code));
    }

    public static void ShouldBeUnauthorized<T>(this IOperationResult<T>? operationResult)
    {
        Assert.NotNull(operationResult);
        Assert.True(operationResult.HasErrors);
        Assert.Contains(ErrorType.Unauthorized, operationResult.Errors.Select(x => x.Type));
        Assert.Contains(ErrorsDescriptions.Unauthorized, operationResult.Errors.Select(x => x.PublicDescription));
    }

    public static void ShouldBeUnauthorized(this IVoidOperationResult? operationResult)
    {
        Assert.NotNull(operationResult);
        Assert.True(operationResult.HasErrors);
        Assert.Contains(ErrorType.Unauthorized, operationResult.Errors.Select(x => x.Type));
        Assert.Contains(ErrorsDescriptions.Unauthorized, operationResult.Errors.Select(x => x.PublicDescription));
    }

    public static void ShouldBeUnauthorizedInDitto<T>(this IOperationResult<T>? operationResult)
    {
        Assert.NotNull(operationResult);
        Assert.True(operationResult.HasErrors);
        Assert.Contains(ErrorType.Unauthorized, operationResult.Errors.Select(x => x.Type));
        Assert.Contains(ErrorsDescriptions.UnauthorizedInDitto, operationResult.Errors.Select(x => x.PublicDescription));
        Assert.Contains(ErrorsCode.UnauthorizedInDitto, operationResult.Errors.Select(x => x.Code));
    }

    public static void ShouldBeForbidden(this IVoidOperationResult? operationResult)
    {
        Assert.NotNull(operationResult);
        Assert.True(operationResult.HasErrors);
        Assert.Contains(ErrorType.Forbidden, operationResult.Errors.Select(x => x.Type));
        Assert.Contains(ErrorsDescriptions.Forbidden, operationResult.Errors.Select(x => x.PublicDescription));
    }

    public static void ShouldBeForbiddenToDeleteThingInDitto(this IVoidOperationResult? operationResult, string thingId)
    {
        Assert.NotNull(operationResult);
        Assert.True(operationResult.HasErrors);
        Assert.Contains(ErrorType.Forbidden, operationResult.Errors.Select(x => x.Type));
        Assert.Contains(
            ErrorsDescriptions.ForbiddenToDeleteThingInDitto(thingId),
            operationResult.Errors.Select(x => x.PublicDescription));
        Assert.Contains(ErrorsCode.Forbidden, operationResult.Errors.Select(x => x.Code));
    }

    public static void ShouldBeForbiddenInDitto(this IVoidOperationResult? operationResult, string thingId)
    {
        Assert.NotNull(operationResult);
        Assert.True(operationResult.HasErrors);
        Assert.Contains(ErrorType.Forbidden, operationResult.Errors.Select(x => x.Type));
        Assert.Contains(
            ErrorsDescriptions.ForbiddenInDitto(thingId),
            operationResult.Errors.Select(x => x.PublicDescription));
        Assert.Contains(ErrorsCode.ForbiddenInDitto, operationResult.Errors.Select(x => x.Code));
    }

    public static void ShouldBeForbiddenInManager(this IVoidOperationResult? operationResult, string thingId)
    {
        Assert.NotNull(operationResult);
        Assert.True(operationResult.HasErrors);
        Assert.Contains(ErrorType.Forbidden, operationResult.Errors.Select(x => x.Type));
        Assert.Contains(ErrorsCode.ForbiddenInManager, operationResult.Errors.Select(x => x.Code));
    }

    public static void ShouldBeForbidden<T>(this IOperationResult<T>? operationResult)
    {
        Assert.NotNull(operationResult);
        Assert.True(operationResult.HasErrors);
        Assert.Contains(ErrorType.Forbidden, operationResult.Errors.Select(x => x.Type));
        Assert.Contains(ErrorsDescriptions.Forbidden, operationResult.Errors.Select(x => x.PublicDescription));
    }

    public static void ShouldBeForbiddenToModifyThingInDitto(this IVoidOperationResult? operationResult, string thingId)
    {
        Assert.NotNull(operationResult);
        Assert.True(operationResult.HasErrors);
        Assert.Contains(ErrorType.Forbidden, operationResult.Errors.Select(x => x.Type));
        Assert.Contains(
            ErrorsDescriptions.Forbidden,
            operationResult.Errors.Select(x => x.PublicDescription));
    }

    public static void ShouldBeSuccess<T>(this IOperationResult<T>? operationResult)
    {
        Assert.NotNull(operationResult);
        Assert.True(operationResult.IsSuccess, $"operationResult Failed - error- {operationResult.Errors.FirstOrDefault()} - count - {operationResult.Errors.Count}");
    }

    public static void ShouldNotBeSuccess<T>(this IOperationResult<T> operationResult)
    {
        Assert.True(operationResult.HasErrors, "operationResult has successful result.");
    }

    public static void ShouldBeSuccess(this IVoidOperationResult? operationResult)
    {
        Assert.NotNull(operationResult);
        Assert.True(operationResult.IsSuccess);
    }
}