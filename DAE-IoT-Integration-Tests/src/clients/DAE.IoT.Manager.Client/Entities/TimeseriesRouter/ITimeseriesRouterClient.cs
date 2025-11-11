using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Results;
using DTx.Base.Common.OperationResultBase;

namespace DAE.IoT.Manager.Client.Entities.TimeseriesRouter;

public interface ITimeseriesRouterClient<THttpClient>
{
    Task<IOperationResult<InfluxHistoryResult>> GetHistoryByThingIdAsync
    (
        string tenantId,
        string thingId,
        Dictionary<string, string> queryParamsList
    );

    Task<IOperationResult<InfluxAggregatedResult>> GetAgregationByAssetGroupAsync
    (
        string tenantId,
        string assetGroup,
        Dictionary<string, string> queryParamsList
    );
    
    Task<IOperationResult<List<AggregatedMetricResult>>> GetAgregationByThingIdAsync
    (
        string tenantId,
        string thingId,
        Dictionary<string, string> queryParamsList
    );
}