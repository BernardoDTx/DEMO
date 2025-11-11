namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Results;

public record LastMetricBeforeDateResult
(
   string? Name,
   object? Value,
   string? MessageType,
   int? Timestamp
);