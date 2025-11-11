namespace R2UT.SparkplugNet.Core;

using R2UT.SparkplugNet.Core.Interfaces;

/// <summary>
/// A class that handles a Sparkplug application.
/// </summary>
public class MetricIdentifierStorage<T> : IMetricIdentifierStorage<T> where T : IMetric, new()
{
    /// <summary>
    /// The metric identifier.
    /// </summary>
    public string ThingId { get; set; }

    /// <summary>
    /// The metric alias.
    /// </summary>
    public ulong Alias { get; set; }

    /// <summary>
    /// The metric data type.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// The metric data.
    /// </summary>
    public T Metric { get; set; } = new();
}
