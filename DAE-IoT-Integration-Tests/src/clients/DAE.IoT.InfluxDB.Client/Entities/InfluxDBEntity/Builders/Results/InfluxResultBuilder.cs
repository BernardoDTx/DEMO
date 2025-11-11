using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Results;
using InfluxDB.Client.Core.Flux.Domain;

namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Builders.Results;

public static class InfluxResultBuilder
{
    public static InfluxHistoryResult BuildInfluxHistoryResult(FluxRecord? record)
    {
        return new InfluxHistoryResult
        (
            Measurement: record!.GetMeasurement(),
            Start: record.GetStart()?.InUtc().ToDateTimeUtc(),
            Stop: record.GetStop()?.InUtc().ToDateTimeUtc(),
            AssetGroup: record.GetValueByKey("group")?.ToString()!,
            NodeId: record.GetValueByKey("nodeId")?.ToString(),
            ThingId: record.GetValueByKey("thing")?.ToString(),
            []
        );
    }

    public static LastMetricBeforeDateResult LastMetricBeforeDateResult(FluxRecord? record)
    {
        return new LastMetricBeforeDateResult
        (
            Name: record!.GetValueByKey("name")?.ToString(),
            Value: record.GetValue(),
            MessageType: record.GetValueByKey("messageType")?.ToString(),
            Timestamp: int.Parse(record.GetValueByKey("_time")?.ToString()!)
        );
    }

    public static Metric BuildMetric(FluxRecord? record)
    {
        return new Metric
        (
            Value: record.GetValue(),
            Timestamp: record.GetTimeInDateTime(),
            Alias: record.GetValueByKey("alias")?.ToString()!,
            Name: record.GetValueByKey("name")?.ToString(),
            Type: record.GetValueByKey("type")?.ToString(),
            MessageType: record.GetValueByKey("messageType")?.ToString()
        );
    }

    public static AggregatedMetricResult BuildAggregatedMetric(FluxRecord? record)
    {
        var value = record!.GetValue();

        return new AggregatedMetricResult
        (
            Value: value != null ? value : "N/A",
            Timestamp: record.GetTimeInDateTime(),
            Name: record.GetValueByKey("name")?.ToString()
        );
    }

    public static HistoricalDeathTimeResult BuildDeathTimeResult(FluxRecord? record)
    {
        return new HistoricalDeathTimeResult
        (
            Timestamp: record.GetTimeInDateTime(),
            MessageType: record.GetValueByKey("messageType")?.ToString()
        );
    }

    public static InfluxAggregatedResult BuildInfluxAggregatedResult(DateTime? start, DateTime? stop, string assetGroup, string measurement, FluxRecord numMetric, string Field)
    {
        return new InfluxAggregatedResult
        (
            Measurement: measurement,
            Type: Field,
            Start: start ?? numMetric.GetStart()?.InUtc().ToDateTimeUtc(),
            Stop: stop ?? numMetric.GetStop()?.InUtc().ToDateTimeUtc(),
            AssetGroup: assetGroup,
            MetricNumAndSumList: []
        );
    }

    public static InfluxMetricNumAndSum BuildInfluxInfluxMetricMeanAndSums(string name, FluxRecord sumMetric, FluxRecord numMetric)
    {
        return new InfluxMetricNumAndSum
        (
            Name: name,
            NumMetrics: numMetric?.GetValueByKey("NumMetrics")?.ToString(),
            SumMetrics: sumMetric?.GetValueByKey("SumMetrics")?.ToString()
        );
    }
}