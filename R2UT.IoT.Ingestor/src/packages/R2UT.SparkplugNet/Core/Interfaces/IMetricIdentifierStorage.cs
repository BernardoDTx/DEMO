namespace R2UT.SparkplugNet.Core.Interfaces;

/// <summary>
/// A class that handles a Sparkplug metric.
/// </summary>
/// <typeparam name="T"></typeparam>
public interface IMetricIdentifierStorage<T> : IReducedKnownDeviceMetric where T : IMetric
{
    /// <summary>
    /// Gets or sets the metric.
    /// </summary>
    T Metric { get; set; }
}

/// <summary>
/// A class that handles a Sparkplug metric identifier.
/// </summary>
public interface IReducedKnownDeviceMetric
{
    /// <summary>
    /// Gets or sets the alias.
    /// </summary>
    ulong Alias { get; set; }

    /// <summary>
    /// Gets or sets the metric name.
    /// </summary>
    string Name { get; set; }
    /// <summary>
    /// Gets or sets the metric type.
    /// </summary>
    string ThingId { get; set; }
}