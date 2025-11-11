using DAE.Authentication.Client.CheckPermissions;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Results;
using DTx.Base.Common.OperationResultBase;

namespace R2UT.IoT.Manager.Entities.Handlers;

public class AggregationHandler
(
    ILogger<AggregationHandler> logger,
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
        string assetGroup = GetPlaceholdersFromContext(AssetGroupPlaceholderKey);
        if (!CheckIfSuperAdminOrIoTManager())
        {
            var Permission = CreatePermissionRequest(assetGroup);

            var userHasPermissionsToHandle = await CheckUserPermissionsAsync(Permission.Item1, new List<string> { Permission.Item2 });

            if (!userHasPermissionsToHandle.Result!.Decision)
                return Forbidden();
        }

        IOperationResult<InfluxAggregatedResult> queryOp = await QueryAggregatedDataAsync(assetGroup);

        return EvaluateOperationResult(queryOp);
    }

    private async Task<IOperationResult<InfluxAggregatedResult>> QueryAggregatedDataAsync(string assetGroup)
    {
        var from = GetValueFromQueryParameter(FromKey);
        var to = GetValueFromQueryParameter(ToKey);
        var name = GetValueFromQueryParameter(NameKey);

        var influxDbService = await GetInfluxDBServiceAsync();

        return await influxDbService
            .QueryAggregatedDataAsync(new InfluxAggregatedParams(assetGroup, from, to, TimeseriesNamespaceMeanPerDay, name));
    }

    // returns /asset-groups/{assetGroupAlias}#assetgroups.read
    private static Tuple<string, string> CreatePermissionRequest(string assetGroup) => new Tuple<string, string>(
        SlashKey +
        AssetGroupUriIdentifierKey +
        SlashKey +
        assetGroup,
        AssetgroupsResourceTypeKey +
        DotKey +
        ReadKey);
}