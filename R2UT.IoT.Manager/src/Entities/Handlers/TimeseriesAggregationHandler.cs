using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Results;
using DTx.Base.Common.OperationResultBase;

namespace R2UT.IoT.Manager.Entities.Handlers;

public class TimeseriesAggregationHandler
(
    ILogger<TimeseriesAggregationHandler> logger,
    IHttpContextAccessor httpContextAccessor
)
    : BaseHandler
(
    logger,
    httpContextAccessor
)
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        string thingId = GetPlaceholdersFromContext(ThingIdKey);
        var from = GetValueFromQueryParameter(FromKey);
        var to = GetValueFromQueryParameter(ToKey);
        int? limit = int.TryParse(GetValueFromQueryParameter(LimitKey), out var limitValue) ? limitValue : null;
        var aggregation = GetValueFromQueryParameter(AggregationKey);
        var window = GetValueFromQueryParameter(WindowKey);
        var precision = GetValueFromQueryParameter(PrecisionKey);
        var weighted = GetValueFromQueryParameter(IsWeightedOperationKey).Equals(Boolean.TrueString, StringComparison.OrdinalIgnoreCase);
        var sort = GetValueFromQueryParameter(SortKey);
        var name = GetValueFromQueryParameter(NameKey);

        var influxDbService = await GetInfluxDBServiceAsync();

        IOperationResult<List<AggregatedMetricResult>> queryOp = await influxDbService
            .QueryHistoryDataWithAggregationOperationsAsync(
                new InfluxDataAggregationParams(thingId, aggregation, window, precision, weighted, from, to, TimeseriesNamespaceHistory, limit, sort, name));

        return EvaluateOperationResult(queryOp);
    }
}
