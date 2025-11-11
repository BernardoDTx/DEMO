namespace DAE.IoT.InfluxDB.Client.Entities.InfluxTaskEntity.Service;

public static class InfluxTaskServiceUris
{
    public static string PublishTaskUri() => "/api/v2/tasks";
    public static string GetOrgIDUri() => "/api/v2/orgs";
}