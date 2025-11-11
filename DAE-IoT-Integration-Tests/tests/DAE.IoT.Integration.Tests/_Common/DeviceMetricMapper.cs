using DAE.IoT.Integration.Tests.Constants;
using DTx.Base.Common.OperationResultBase;
using R2UT.SparkplugNet.Core.Data;
using R2UT.SparkplugNet.Core.Interfaces;

namespace DAE.IoT.Integration.Tests.Common;

public static class DeviceMetricMapper
{
    public static async Task<IVoidOperationResult> PopulateDeviceMetricMapAsync(string thingId, IKnownDeviceMetricsDatabase database)
    {
        List<DeviceMetricMap> metricsList = [.. MetricAliasMap.SimulatorKnownMetrics
            .Select(pair => new DeviceMetricMap
            {
                Alias = (ulong)pair.Key,
                Name = pair.Value,
                ThingId = thingId,
                PhysicalDeviceName = null
            })];

        return await database.AddDeviceMetricsAsync(metricsList);
    }
}