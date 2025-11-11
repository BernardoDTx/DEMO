using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DTx.Base.Common.OperationResultBase;
using LazyCache;
using R2UT.IoT.Manager.Entities.CachedObjects.InfluxDB.Interfaces;

namespace R2UT.IoT.Manager.Entities.CachedObjects.InfluxDB;

public class CachedInfluxDBSettingsStore(IAppCache appCache, InfluxDBSettingsStore influxDBSettingsStore) : IInfluxDBSettingsStore
{
    private readonly IAppCache appCache = appCache;
    private readonly InfluxDBSettingsStore influxDBSettingsStore = influxDBSettingsStore;

    public async Task<IOperationResult<InfluxDBSettings>> GetInfluxDBSettingsAsync(string key, string path)
    {
        return await appCache.GetOrAddAsync(
            $"{path}/{key}",
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(4);
                return await influxDBSettingsStore.GetInfluxDBSettingsAsync(key, path);
            });
    }
}