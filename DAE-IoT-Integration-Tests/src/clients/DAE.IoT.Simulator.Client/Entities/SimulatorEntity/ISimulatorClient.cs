using DAE.IoT.Simulator.Client.Entities.SimulatorEntity.Results;
using DTx.Base.Common.OperationResultBase;

namespace DAE.IoT.Simulator.Client.Entities.SimulatorEntity;

public interface ISimulatorClient<THttpClient>
{
    Task<IVoidOperationResult> SimulateDeviceRandomDataAsync(string device);

    Task<IVoidOperationResult> SimulateDeviceDataAsync(string device, Dictionary<string, object> metrics);

    Task<IVoidOperationResult> SimulateDeviceDeathAsync(string device);

    Task<IOperationResult<List<LastMetricResult>>> GetLastMetricsByDeviceAsync(string device);
}