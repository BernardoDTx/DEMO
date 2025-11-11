namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;

public record InfluxDataAggregationParams(
    string ThingId,
    string Aggregation,
    string Window,
    string? Precision,
    bool IsWeightedOperation,
    string? From,
    string? To,
    string? TimeseriesNamespace,
    int? Limit,
    string? Sort,
    string? Name
) : InfluxHistoryParams (ThingId, From, To, TimeseriesNamespace, Limit, Sort, Name);