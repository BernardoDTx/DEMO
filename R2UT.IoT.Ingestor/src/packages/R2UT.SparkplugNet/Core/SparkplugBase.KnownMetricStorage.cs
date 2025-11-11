// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SparkplugBase.KnownMetricStorage.cs" company="Hämmer Electronics">
// The project is licensed under the MIT license.
// </copyright>
// <summary>
//   A base class for all Sparkplug applications, nodes and devices.
// </summary>
// --------------------------------------------------------------------------------------------------------------------


using DTx.Base.Common.LoggingExtensions;
using DTx.Base.Common.Misc;
using R2UT.SparkplugNet.Core.Exceptions;
using R2UT.SparkplugNet.Core.Interfaces;
using R2UT.SparkplugNet.VersionB.Data;

namespace R2UT.SparkplugNet.Core;
/// <inheritdoc cref="ISparkplugConnection{T}" />
/// <summary>
/// A base class for all Sparkplug applications, nodes and devices.
/// </summary>
/// <seealso cref="ISparkplugConnection{T}" />
public partial class SparkplugBase<T> : ISparkplugConnection<T> where T : IMetric, new()
{
    /// <summary>
    /// A class to handle the known metric storage.
    /// </summary>
    public class KnownMetricStorage
    {
        /// <summary>
        /// Gets the metrics/>.
        /// </summary>
        public ConcurrentBag<IMetricIdentifierStorage<T>> KnownMetrics { get; protected set; } = [];

        /// <summary>
        /// Gets the devices/>.
        /// </summary>
        public HashSet<string> KnownDevices { get; protected set; } = [];

        /// <summary>
        /// Gets a value indicating whether the full metric data should be published on reconnect.
        /// </summary>
        public bool PublishKnownDeviceMetricsOnReconnect { get; }

        /// <summary>
        /// Gets a value indicating whether the database is an in-memory database.
        /// </summary>
        public bool IsInMemoryDatabase { get; init; }

        /// <summary>
        /// The logger.
        /// </summary>
        public readonly ILogger<KnownMetricStorage> Logger;

        /// <summary>
        /// The database.
        /// </summary>
        public readonly IKnownDeviceMetricsDatabase? Database;

        /// <summary>
        /// Initializes a new instance of the <see cref="KnownMetricStorage"/> class. This will store data in some kind of database.
        /// </summary>
        public KnownMetricStorage(IKnownDeviceMetricsDatabase database, bool publishKnownDeviceMetricsOnReconnect = false)
        {
            this.Logger = LoggerProvider.GetLogger<KnownMetricStorage>();
            this.PublishKnownDeviceMetricsOnReconnect = publishKnownDeviceMetricsOnReconnect;
            this.IsInMemoryDatabase = false;
            this.Database = database;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KnownMetricStorage"/> class. This will store data in Memory
        /// </summary>
        public KnownMetricStorage(bool publishKnownDeviceMetricsOnReconnect = false)
        {
            this.Logger = LoggerProvider.GetLogger<KnownMetricStorage>();
            this.PublishKnownDeviceMetricsOnReconnect = publishKnownDeviceMetricsOnReconnect;
            this.IsInMemoryDatabase = true;
            this.Database = null;
        }

        /// <summary>
        /// Adds a version B metric to the known metrics.
        /// </summary>
        /// <param name="versionBMetric">The metric.</param>
        /// <param name="thingId"></param>
        /// <exception cref="InvalidMetricException">Thrown if the metric is invalid.</exception>
        public void AddMetric(T versionBMetric, string thingId)
        {
            if (versionBMetric is Metric metric)
            {
                // Check the alias of the metric.
                if (metric.Name is null)
                {
                    throw new InvalidMetricException($"A metric without a name is not allowed.");
                }

                // Check the alias of the metric.
                if (thingId.IsNullOrEmpty())
                {
                    throw new InvalidMetricException($"Can't store metrics without thingId.");
                }

                // Check the alias of the metric.
                if (metric.Alias is null)
                {
                    throw new InvalidMetricException($"A metric without an alias is not allowed.");
                }

                // Check the value of the metric.
                if (metric.Value is null)
                {
                    throw new InvalidMetricException($"A metric without a current value is not allowed.");
                }

                var currentMetric = new MetricIdentifierStorage<T>
                {
                    ThingId = thingId,
                    Alias = (ulong)metric.Alias,
                    Name = metric.Name,
                };

                if (PublishKnownDeviceMetricsOnReconnect)
                {
                    currentMetric.Metric = versionBMetric; //only store the metric if we want to publish it on reconnect
                }

                var existentsMetric = this.KnownMetrics
                    .Where(x => x.ThingId == thingId && (x.Alias == metric.Alias || x.Name == metric.Name))
                    .ToList();

                if (existentsMetric is not null && existentsMetric.Count > 0)
                {
                    KnownMetrics = [.. KnownMetrics.Where(x => !existentsMetric.Contains(x))];
                }

                this.KnownMetrics.Add(currentMetric);
                this.KnownDevices.Add(thingId);

                return;
            }

            throw new InvalidMetricException($"The metric cast didn't work properly.");
        }

        /// <summary>
        /// Removes all metrics with the given thingId.
        /// </summary>
        /// <param name="thingId"></param>
        public void RemoveMetricsByThingId(string thingId)
        {
            // Remove all metrics with the given thingId.
            this.KnownMetrics = [.. this.KnownMetrics.Where(m => !m.ThingId.StartsWith(thingId + ":") && m.ThingId != thingId)];
            this.KnownDevices = [.. this.KnownDevices.Where(d => !d.StartsWith(thingId + ":") && d != thingId)];
        }
    }
}
