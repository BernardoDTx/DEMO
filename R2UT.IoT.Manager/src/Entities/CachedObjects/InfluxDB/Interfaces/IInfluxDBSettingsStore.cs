using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DTx.Base.Common.OperationResultBase;

namespace R2UT.IoT.Manager.Entities.CachedObjects.InfluxDB.Interfaces;

public interface IInfluxDBSettingsStore
{
    Task<IOperationResult<InfluxDBSettings>> GetInfluxDBSettingsAsync(string key, string path);
}
