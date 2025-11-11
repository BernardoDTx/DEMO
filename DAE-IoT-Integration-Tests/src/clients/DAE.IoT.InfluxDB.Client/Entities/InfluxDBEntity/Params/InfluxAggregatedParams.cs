namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;

public record InfluxAggregatedParams(
    string AssetGroup,
    string? From = null,
    string? To = null,
    string? TimeseriesNamespace = "mean_per_day",
    string? Name = ""
);