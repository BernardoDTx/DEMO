namespace DAE.IoT.Manager.Client.Entities.TimeseriesRouter;

public static class TimeseriesRouterClientUris
{
    private static string QueryParams
    (
        Dictionary<string, string> queryParamsList
    ) 
    {
        string queryParams = "";

        foreach(string key in queryParamsList.Keys)
        {
            queryParams += key + "=" + queryParamsList[key] + "&";
        }

        if (queryParams.EndsWith('&'))
        {
            queryParams = queryParams.TrimEnd('&');
        }

        return queryParams;
    }

    private static string TenantByAliasUri(string commonPrefix, string tenantId) => $"{commonPrefix}/tenants/{tenantId}";

    public static string HistoryByThingIdUri(string commonPrefix, string tenantId, string thingId, Dictionary<string, string> queryParamsList)
        => $@"{TenantByAliasUri(commonPrefix, tenantId)}/things/{thingId}/timeseries/history?{QueryParams(queryParamsList)}";
        
    public static string AggregationByAssetGroupUri(string commonPrefix, string tenantId, string assetGroup, Dictionary<string, string> queryParamsList) 
        => $"{TenantByAliasUri(commonPrefix, tenantId)}/aggregation/{assetGroup}/timeseries/stats?{QueryParams(queryParamsList)}";

    public static string AggregationByThingIdUri(string commonPrefix, string tenantId, string thingId, Dictionary<string, string> queryParamsList)
        => $"{TenantByAliasUri(commonPrefix, tenantId)}/things/{thingId}/timeseries/aggregation?{QueryParams(queryParamsList)}";
}