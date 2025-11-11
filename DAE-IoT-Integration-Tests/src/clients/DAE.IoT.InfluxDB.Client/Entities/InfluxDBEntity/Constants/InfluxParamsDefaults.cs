namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Constants;

public static class InfluxParamsDefaults
{
    public const string DefaultTimeseriesNamespace = "history";
    public const int DefaultLimit = 200;
    public const string DefaultSort = "asc";
    public const string DefaultWeightedOperation = "true";
    public const string Precision = "1s";
    public const int MaxLimit = 1000;
}