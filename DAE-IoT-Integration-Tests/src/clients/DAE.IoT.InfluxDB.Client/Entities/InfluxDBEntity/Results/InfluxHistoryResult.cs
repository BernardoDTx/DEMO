namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Results;

public record InfluxHistoryResult
(
    string Measurement,
    DateTime? Start,
    DateTime? Stop,
    string? AssetGroup,
    string? NodeId,
    string? ThingId,
    List<Metric> Metrics
);

public record Metric
(
   string? Name,
   string? Alias,
   object? Value,
   string? Type,
   DateTime? Timestamp,
   string? MessageType
);
