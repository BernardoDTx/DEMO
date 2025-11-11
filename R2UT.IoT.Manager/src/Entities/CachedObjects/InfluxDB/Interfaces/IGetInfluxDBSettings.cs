using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DTx.Base.Common.OperationResultBase;

namespace R2UT.IoT.Manager.Entities.CachedObjects.InfluxDB.Interfaces;

public interface IGetInfluxDBSettings
{
    Task<IOperationResult<InfluxDBSettings>> ExecuteAsync();

    IOperationResult<InfluxDBSettings> Execute();
}