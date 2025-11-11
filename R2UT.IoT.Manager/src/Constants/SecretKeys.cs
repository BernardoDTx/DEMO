using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using R2UT.IoT.Manager.Entities.CachedObjects.Ditto;

namespace R2UT.IoT.Manager.Constants;

public static class SecretKeys
{
    public class DittoSettingsKeys
    {
        public const string Key = nameof(DittoSettings);

        public static string GetPath(Guid tenantId) =>
         $"/Tenants/{tenantId}/Ditto/";
    }

    public class InfluxDBSettingsKeys
    {
        public const string Key = nameof(InfluxDBSettings);

        public static string GetPath(Guid tenantId) =>
          $"/Tenants/{tenantId}/InfluxDB/";
    }
}
