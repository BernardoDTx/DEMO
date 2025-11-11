namespace R2UT.SparkplugNet.Core.Common;

/// <summary>
/// A class that contains helper methods for Sparkplug.
/// </summary>
public static class SparkplugThingHelpers
{
    /// <summary>
    /// Generates a ThingId for the given group, edge node and device.
    /// </summary>
    /// <param name="GroupIdentifier"></param>
    /// <param name="EdgeNodeIdentifier"></param>
    /// <param name="DeviceIdentifier"></param>
    /// <returns></returns>
    public static string GetThingId(string GroupIdentifier, string EdgeNodeIdentifier, string? DeviceIdentifier = null)
    {
        var nodeId = GroupIdentifier + ":" + EdgeNodeIdentifier;
        var tenantAlias = GroupIdentifier.Split(':')[0];

        nodeId = tenantAlias + ":" + nodeId;

        return string.IsNullOrEmpty(DeviceIdentifier)
            ? nodeId
            : nodeId + ":" + DeviceIdentifier;
    }
}