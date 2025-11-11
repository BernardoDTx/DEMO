using System.Linq.Expressions;
using DTx.Base.Common.OperationResultBase;
using R2UT.SparkplugNet.Core.Data;

namespace R2UT.SparkplugNet.Core.Interfaces;

/// <summary>
/// A class that handles the known device metrics storage.
/// </summary>
public interface IKnownDeviceMetricsDatabase
{
    /// <summary>
    /// Adds the device metrics to the storage.
    /// </summary>
    /// <param name="reducedKnowDeviceMetrics"></param>
    /// <returns>IVoidOperationResult</returns>
    Task<IVoidOperationResult> AddDeviceMetricsAsync(List<DeviceMetricMap> reducedKnowDeviceMetrics);

    /// <summary>
    /// Removes the device metrics from the storage.
    /// </summary>
    /// <returns>IVoidOperationResult</returns>
    Task<IVoidOperationResult> ClearStorageAsync();

    /// <summary>
    /// Gets the device metrics from the storage.
    /// </summary>
    /// <param name="predicate"></param>
    /// <returns></returns>
    Task<IOperationResult<List<DeviceMetricMap>>> GetDeviceMetricsAsync(Expression<Func<DeviceMetricMap, bool>> predicate);

    /// <summary>
    /// Asynchronously retrieves a list of device metrics associated with the specified Thing ID.
    /// </summary>
    /// <remarks>This method is typically used to query metrics for devices associated with a specific Thing
    /// in an IoT system. Ensure that the provided Thing ID is valid and corresponds to an existing Thing in the
    /// system.</remarks>
    /// <param name="thingId">The unique identifier of the Thing for which device metrics are requested. Cannot be null or empty.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains an <see cref="IOperationResult{T}"/>
    /// object with a list of <see cref="DeviceMetricMap"/> instances representing the device metrics. If the operation
    /// fails, the result will include error details.</returns>
    Task<IOperationResult<List<DeviceMetricMap>>> GetDeviceMetricsAsync(string thingId);

    /// <summary>
    /// Removes the device metrics from the storage.
    /// </summary>
    /// <param name="predicate"></param>
    /// <returns>IVoidOperationResult</returns>
    Task<IVoidOperationResult> RemoveDeviceMetricsAsync(Expression<Func<DeviceMetricMap, bool>> predicate);
}