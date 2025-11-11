using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Results;
using DTx.Base.Common.OperationResultBase;

namespace R2UT.IoT.Manager.Entities.Handlers;

public class TimeseriesHistoryHandler
(
    ILogger<TimeseriesHistoryHandler> logger,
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
        var sort = GetValueFromQueryParameter(SortKey);
        var name = GetValueFromQueryParameter(NameKey);

        var influxDbService = await GetInfluxDBServiceAsync();

        IOperationResult<InfluxHistoryResult> queryOp = await influxDbService
            .QueryHistoryDataAsync(new InfluxHistoryParams(thingId, from, to, TimeseriesNamespaceHistory, limit, sort, name));

        return EvaluateOperationResult(queryOp);
    }
}
