using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Results;
using DTx.Base.Common.OperationResultBase;

namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;

public interface IInfluxDBService
{
    Task<IOperationResult<InfluxHistoryResult>> QueryHistoryDataAsync(InfluxHistoryParams histParams);
    Task<IOperationResult<List<AggregatedMetricResult>>> QueryHistoryDataWithAggregationOperationsAsync(InfluxDataAggregationParams parameters);
    Task<IOperationResult<InfluxAggregatedResult>> QueryAggregatedDataAsync(InfluxAggregatedParams aggrParams);
    Task<IVoidOperationResult> DeletePointsAsync(DeletePointsParams deleteParams);
    Task<IVoidOperationResult> InsertDeviceMetricAsync(InsertDeviceParams insertParams);
    Task<IVoidOperationResult> PerformTasksForNLevelsAsync(int levels, string outputDir);
    Task<IVoidOperationResult> WritePointsAsync(List<InsertDeviceParams> insertParams);
    Task<IVoidOperationResult> InsertAnyPointAsync(List<(string key, string value)> insertParams);
}