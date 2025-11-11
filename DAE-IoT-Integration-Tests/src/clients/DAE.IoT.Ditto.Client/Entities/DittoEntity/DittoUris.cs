namespace DAE.IoT.Ditto.Client.Entities.DittoEntity;

public static class DittoClientUris
{
    public static string ThingByIdUri(string commonPrefix, string thingId) => $"{commonPrefix}/things/{thingId}";

    public static string ThingsSearchUri(string commonPrefix, string searchParams) => $"{commonPrefix}/search/things?{searchParams}";

    public static string PolicyByIdUri(string commonPrefix, string policyId) => $"{commonPrefix}/policies/{policyId}";

    public static string ConnectionsUri(string commonPrefix, bool idsOnly = true) => $"{commonPrefix}/connections?ids-only={idsOnly}";

    public static string CommandUri(string commonPrefix, string thingId, string commandAlias, int timeout) => $"{commonPrefix}/things/{thingId}/inbox/messages/metrics/properties/{commandAlias}/commands/set?timeout={timeout}";

    public static string PatchThingPropertyUri(string commonPrefix, string thingId, string propertyPath) => $"{ThingByIdUri(commonPrefix, thingId)}/{propertyPath}";
}