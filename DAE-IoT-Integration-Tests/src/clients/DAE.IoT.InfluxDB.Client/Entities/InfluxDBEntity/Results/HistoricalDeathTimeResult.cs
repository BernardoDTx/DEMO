namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Results;

public record HistoricalDeathTimeResult
(
   DateTime? Timestamp,
   string? MessageType
);