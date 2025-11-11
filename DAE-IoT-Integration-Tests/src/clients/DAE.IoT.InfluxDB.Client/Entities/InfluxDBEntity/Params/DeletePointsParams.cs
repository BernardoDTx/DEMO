namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;

public record DeletePointsParams(
    DateTime StartTime,
    DateTime StopTime,
    string Predicate
);