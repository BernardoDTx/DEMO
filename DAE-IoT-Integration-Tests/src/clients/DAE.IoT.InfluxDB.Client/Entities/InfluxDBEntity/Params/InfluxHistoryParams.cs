namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;

public record InfluxHistoryParams(
    string ThingId,
    string? From,
    string? To,
    string? TimeseriesNamespace,
    int? Limit,
    string? Sort,
    string? Name
);