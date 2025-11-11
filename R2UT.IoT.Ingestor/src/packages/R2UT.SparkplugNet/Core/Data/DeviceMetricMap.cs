using R2UT.SparkplugNet.Core.Interfaces;

namespace R2UT.SparkplugNet.Core.Data;

public class DeviceMetricMap : IReducedKnownDeviceMetric
{
    public string ThingId { get; set; } 

    public ulong Alias { get; set; }

    public string Name { get; set; }

    public string? PhysicalDeviceName { get; set; } = null;
}