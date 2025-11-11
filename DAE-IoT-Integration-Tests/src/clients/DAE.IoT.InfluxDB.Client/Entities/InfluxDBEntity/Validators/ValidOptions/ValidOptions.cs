namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Validators;

public static class ValidOptions
{
    public static readonly List<string> ValidAggregationOptions = new() { "sum", "count", "mean", "min", "max", "first", "last", "median", "mode" };
    public static readonly List<string> ValidSortOptions = new() { "asc", "desc" };
    public static readonly List<string> WeightedOperationOptions = new() { "true", "false" };
}