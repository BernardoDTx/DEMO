using DAE.IoT.InfluxDB.Client.Entities.InfluxTaskEntity.Params;
using DTx.Base.Common.OperationResultBase;

namespace DAE.IoT.InfluxDB.Client.Entities.InfluxTaskEntity.Service;

public interface IInfluxTaskService
{
    Task<IVoidOperationResult> PublishTaskAsync(PublishTaskParams publishTaskParams);
    Task<IOperationResult<string>> GetOrgIDAsync(string orgName);
}