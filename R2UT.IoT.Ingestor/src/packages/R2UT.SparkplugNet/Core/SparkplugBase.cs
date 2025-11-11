// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SparkplugBase.cs" company="Hämmer Electronics">
// The project is licensed under the MIT license.
// </copyright>
// <summary>
//   A base class for all Sparkplug applications, nodes and devices.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace R2UT.SparkplugNet.Core;

using R2UT.SparkplugNet.Core.Enumerations;
using R2UT.SparkplugNet.Core.Interfaces;
using R2UT.SparkplugNet.Core.Messages;

/// <inheritdoc cref="ISparkplugConnection{T}"/>
/// <summary>
/// A base class for all Sparkplug applications, nodes and devices.
/// </summary>
/// <typeparam name="T">The type parameter.</typeparam>
/// <seealso cref="ISparkplugConnection{T}"/>
public partial class SparkplugBase<T> : ISparkplugConnection<T> where T : IMetric, new()
{
    /// <summary>
    /// The message generator.
    /// </summary>
    internal readonly SparkplugMessageGenerator messageGenerator;

    /// <summary>
    /// The MQTT client.
    /// </summary>
    internal readonly IMqttClient client;

    /// <summary>
    /// The known metrics.
    /// </summary>
    protected KnownMetricStorage knownMetrics;

    private readonly SparkplugSpecificationVersion specificationVersion;

    /// <inheritdoc cref="ISparkplugConnection{T}"/>
    /// <summary>
    /// Initializes a new instance of the <see cref="SparkplugBase{T}"/> class.
    /// </summary>
    /// <seealso cref="ISparkplugConnection{T}"/>
    public SparkplugBase()
        : this(new KnownMetricStorage(), SparkplugSpecificationVersion.Version30)
    {
    }

    /// <inheritdoc cref="ISparkplugConnection{T}"/>
    /// <summary>
    /// Initializes a new instance of the <see cref="SparkplugBase{T}"/> class.
    /// </summary>
    /// <param name="knownMetricsStorage">The known metrics storage.</param>
    /// <param name="specificationVersion"></param>
    /// <seealso cref="ISparkplugConnection{T}"/>
    public SparkplugBase(KnownMetricStorage knownMetricsStorage, SparkplugSpecificationVersion specificationVersion)
    {
        this.knownMetrics = knownMetricsStorage;
        this.specificationVersion = specificationVersion;
        this.NameSpace = SparkplugNamespace.VersionB;
        this.client = new MqttClientFactory().CreateMqttClient();
        this.messageGenerator = new SparkplugMessageGenerator();
    }

    /// <summary>
    /// Gets or sets the MQTT client options.
    /// </summary>
    internal MqttClientOptions? ClientOptions { get; set; }

    /// <summary>
    /// Gets the last sequence number. Starts at 0 as it is incremented after the publishing (For the device and node relevant only).
    /// </summary>
    protected int LastSequenceNumber { get; private set; }

    /// <summary>
    /// Gets the last session number. Starts at -1 as it is incremented before the connect already.
    /// </summary>
    protected long LastSessionNumber { get; private set; } = -1;

    /// <summary>
    /// Gets the Sparkplug namespace.
    /// </summary>
    protected SparkplugNamespace NameSpace { get; }

    /// <summary>
    /// Gets a value indicating whether this instance is connected.
    /// </summary>
    public bool IsConnected => this.client.IsConnected;

    /// <summary>
    /// Gets or sets a value indicating whether this instance is running.
    /// </summary>
    public bool IsRunning { get; protected set; }

    /// <summary>
    /// Gets the known metric names.
    /// </summary>
    public IEnumerable<IMetricIdentifierStorage<T>> KnownMetrics => this.knownMetrics.KnownMetrics;

    /// <summary>
    /// Gets the known metrics storage.
    /// </summary>
    public KnownMetricStorage KnownMetricsStorage => this.knownMetrics;

    /// <summary>
    /// Resets the last sequence number.
    /// </summary>
    internal void ResetLastSequenceNumber()
    {
        this.LastSequenceNumber = 0;
    }

    /// <summary>
    /// Increments the last sequence number.
    /// </summary>
    internal void IncrementLastSequenceNumber()
    {
        if (this.LastSequenceNumber == 255)
        {
            this.LastSequenceNumber = 0;
        }
        else
        {
            this.LastSequenceNumber++;
        }
    }

    /// <summary>
    /// Increments the last session number.
    /// </summary>
    internal void IncrementLastSessionNumber()
    {
        if (this.LastSessionNumber == long.MaxValue)
        {
            this.LastSessionNumber = 0;
        }
        else
        {
            this.LastSessionNumber++;
        }
    }
}
