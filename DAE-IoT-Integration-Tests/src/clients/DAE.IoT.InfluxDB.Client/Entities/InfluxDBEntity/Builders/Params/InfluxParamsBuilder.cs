using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Constants;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DTx.Base.Common.Misc;

namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Builders.Params;

public static class InfluxParamsBuilder
{
    public static InfluxHistoryParams BuildInfluxHistoryParamsWithDefaults(InfluxHistoryParams histParams)
    {
        return new InfluxHistoryParams
        (
            ThingId: histParams.ThingId,
            From: histParams.From.IfIsNullOrEmptyThen(DatetimeConstants.UnixEpochStr),
            To: histParams.To.IfIsNullOrEmptyThen(DatetimeConstants.Now()),
            TimeseriesNamespace: histParams.TimeseriesNamespace.IfIsNullOrEmptyThen(InfluxParamsDefaults.DefaultTimeseriesNamespace),
            Limit: histParams.Limit ?? InfluxParamsDefaults.DefaultLimit,
            Sort: histParams.Sort.IfIsNullOrEmptyThen(InfluxParamsDefaults.DefaultSort),
            Name: histParams.Name
        );
    }
    
    public static InfluxDataAggregationParams BuildInfluxDataAggregationParamsWithDefaults(InfluxDataAggregationParams aggParams)
    {
        return new InfluxDataAggregationParams
        (
            ThingId: aggParams.ThingId,
            Aggregation: aggParams.Aggregation,
            Window: aggParams.Window,
            Precision: aggParams.Precision.IfIsNullOrEmptyThen(InfluxParamsDefaults.Precision),
            IsWeightedOperation: aggParams.IsWeightedOperation,
            From: aggParams.From.IfIsNullOrEmptyThen(DatetimeConstants.UnixEpochStr),
            To: aggParams.To.IfIsNullOrEmptyThen(DatetimeConstants.Now()),
            TimeseriesNamespace: aggParams.TimeseriesNamespace.IfIsNullOrEmptyThen(InfluxParamsDefaults.DefaultTimeseriesNamespace),
            Limit: aggParams.Limit ?? InfluxParamsDefaults.DefaultLimit,
            Sort: aggParams.Sort.IfIsNullOrEmptyThen(InfluxParamsDefaults.DefaultSort),
            Name: aggParams.Name
        );
    }
}