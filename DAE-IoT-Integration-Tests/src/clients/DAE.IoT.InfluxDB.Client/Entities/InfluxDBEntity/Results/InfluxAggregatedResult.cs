namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Results;

public record InfluxAggregatedResult
(
    string Measurement,
    string Type,
    DateTime? Start,
    DateTime? Stop,
    string AssetGroup,
    List<InfluxMetricNumAndSum> MetricNumAndSumList
);

public record InfluxMetricNumAndSum
(
    string Name,
    string NumMetrics,
    string SumMetrics
);
