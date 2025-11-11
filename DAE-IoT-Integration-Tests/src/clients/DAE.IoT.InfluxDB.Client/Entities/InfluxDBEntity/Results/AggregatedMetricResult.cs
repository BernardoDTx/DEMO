namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Results;

public record AggregatedMetricResult
(
   string? Name,
   object? Value,
   DateTime? Timestamp
);