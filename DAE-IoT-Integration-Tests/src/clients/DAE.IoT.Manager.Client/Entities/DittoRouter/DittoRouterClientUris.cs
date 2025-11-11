namespace DAE.IoT.Manager.Client.Entities.DittoRouter;

public static class DittoRouterClientUris
{
    private static string TenantByAliasUri(string commonPrefix, string tenantId) => $"{commonPrefix}/tenants/{tenantId}";

    private static string ThingsUri(string commonPrefix, string tenantId) => $"{TenantByAliasUri(commonPrefix, tenantId)}/things";

    public static string ThingByIdUri(string commonPrefix, string tenantId, string thingId) => $"{TenantByAliasUri(commonPrefix, tenantId)}/things/{thingId}";

    public static string ThingAttributesByIdUri(string commonPrefix, string tenantId, string thingId) => $"{ThingByIdUri(commonPrefix, tenantId,thingId)}/attributes";

    public static string ThingFeaturesByIdUri(string commonPrefix, string tenantId, string thingId) => $"{ThingByIdUri(commonPrefix, tenantId,thingId)}/features";

    public static string ThingByIdwithPathUri(string commonPrefix, string tenantId, string thingId, string path) => $"{ThingByIdUri(commonPrefix, tenantId,thingId)}/{path}";

    public static string ThingsSearchUri(string commonPrefix, string tenantId, string searchParams) => $"{TenantByAliasUri(commonPrefix, tenantId)}/search/things?{searchParams}";

    public static string ThingsSearchCountUri(string commonPrefix, string tenantId, string searchParams) => $"{TenantByAliasUri(commonPrefix, tenantId)}/search/things/count?{searchParams}";

    public static string CommandsUri(string commonPrefix, string tenantId) => $"{ThingsUri(commonPrefix, tenantId)}/commands";

    public static string CommandsBulkUri(string commonPrefix, string tenantId) => $"{ThingsUri(commonPrefix, tenantId)}/commands/bulk";

    public static string ThingCommandsByIdUri(string commonPrefix, string tenantId, string thingId) => $"{ThingByIdUri(commonPrefix, tenantId,thingId)}/commands";
    
    public static string ThingMetricsByIdUri(string commonPrefix, string tenantId, string thingId) => $"{ThingByIdUri(commonPrefix, tenantId,thingId)}/metrics";
}