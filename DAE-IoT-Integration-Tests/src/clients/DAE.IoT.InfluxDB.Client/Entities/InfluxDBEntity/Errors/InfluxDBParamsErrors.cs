using DTx.Base.Common.ErrorHandler;

namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Errors;

public static class InfluxDBParamsErrors
{
    public static Error UndefinedThingId() => ErrorHelpers.GetError(
        ErrorType.Validation,
        "The required parameter \"ThingId\" is undefined.");

    public static Error UndefinedAssetGroup() => ErrorHelpers.GetError(
        ErrorType.Validation,
        "The required parameter \"AssetGroup\" is undefined.");

    public static Error InvalidDateFormat(string parameterName) => ErrorHelpers.GetError(
        ErrorType.Validation,
        $"The parameter \"{parameterName}\" must be in format yyyy-MM-ddTHH:mm:ss.fffZ.");

    public static Error InvalidLimit() => ErrorHelpers.GetError(
        ErrorType.Validation,
        "The parameter \"Limit\" must be a number less than or equal to 1000.");

    public static Error InvalidOptions(string parameterName, List<string> ValidAggregationOptions) => ErrorHelpers.GetError(
        ErrorType.Validation,
        $"The parameter \"{parameterName}\" must be one of the following values: {string.Join(", ", ValidAggregationOptions)}.");

    public static Error FromMustBeEarlierThanTo() => ErrorHelpers.GetError(
        ErrorType.Validation,
        "The parameter \"From\" must be earlier than \"To\".");

    public static Error UndefinedAggregation() => ErrorHelpers.GetError(
        ErrorType.Validation,
        "The required parameter \"Aggregation\" is undefined.");

    public static Error UndefinedWindow() => ErrorHelpers.GetError(
        ErrorType.Validation,
        "The required parameter \"Window\" is undefined.");

    public static Error InvalidInfluxTime(string parameterName) => ErrorHelpers.GetError(
        ErrorType.Validation,
        $"The parameter \"{parameterName}\" must be a valid Flux duration literal (e.g., 10s, 1m, 1h, 1d).");
}