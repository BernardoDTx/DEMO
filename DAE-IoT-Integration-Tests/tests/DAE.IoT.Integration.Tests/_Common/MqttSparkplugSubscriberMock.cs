using Microsoft.Extensions.Logging;
using R2UT.IoT.Ingestor.Entities.SparkplugApp.Subscribers;
using R2UT.SparkplugNet.Core;
using R2UT.SparkplugNet.Core.Application;
using R2UT.SparkplugNet.Core.Enumerations;
using R2UT.SparkplugNet.VersionB;
using R2UT.SparkplugNet.VersionB.Data;

namespace DAE.IoT.Integration.Tests.Common;

public class MqttSparkplugSubscriberMock : IMqttSparkplugSubscriberMock
{
    private readonly SparkplugApplication _application;
    private readonly ILogger<SparkplugEventListener> _logger;
    private readonly SparkplugApplicationOptions _applicationOptions;
    private readonly IMqttMessageReceived _mqttMessageReceived;

    public MqttSparkplugSubscriberMock
    (
        SparkplugApplication application,
        ILogger<SparkplugEventListener> logger,
        SparkplugApplicationOptions applicationOptions,
        IMqttMessageReceived mqttMessageReceived)
    {
        _logger = logger;
        _application = application;
        _applicationOptions = applicationOptions;

        #region Events
        // Handles the application's connected and disconnected events.
        _application.Connected += OnConnectedAsync;
        _application.Disconnected += OnDisconnectedAsync;

        // Handles the application's device related events.
        _application.DeviceBirthReceived += OnDBirthReceivedAsync;
        _application.DeviceDataReceived += OnDDataReceivedAsync;
        _application.DeviceDeathReceived += OnDDeathReceivedAsync;

        // Handles the application's node related events.
        _application.NodeBirthReceived += OnNBirthReceivedAsync;
        _application.NodeDataReceived += OnNDataReceivedAsync;
        _application.NodeDeathReceived += OnNDeathReceivedAsync;
        _mqttMessageReceived = mqttMessageReceived;
        #endregion
    }

    public async Task StartAsync()
    {
        await _application.Start(_applicationOptions);
    }

    public async Task StopAsync()
    {
        await _application.Stop();
    }

    #region Birth
    private async Task OnNBirthReceivedAsync(SparkplugBase<Metric>.NodeBirthEventArgs args)
    {
        _logger.LogInformation($"{nameof(SparkplugEventListener)}.{nameof(OnNBirthReceivedAsync)}: Processing a NBIRTH from node {args.ThingId}.");

        string assetGroup = args.GroupIdentifier;
        string nodeId = args.EdgeNodeIdentifier;
        _mqttMessageReceived.OnMessageReceived(new MqttSparkplugMessage
        (
            args.ThingId,
            assetGroup,
            nodeId,
            null,
            SparkplugMessageType.NodeBirth,
            args.Metrics.ToArray()
        ));
    }

    private async Task OnDBirthReceivedAsync(SparkplugBase<Metric>.DeviceBirthEventArgs args)
    {
        _logger.LogInformation($"{nameof(SparkplugEventListener)}.{nameof(OnDBirthReceivedAsync)}: Processing a DBIRTH from device {args.ThingId}.");

        string assetGroup = args.GroupIdentifier;
        string nodeId = args.EdgeNodeIdentifier;

        _mqttMessageReceived.OnMessageReceived(new MqttSparkplugMessage
        (
            args.ThingId,
            assetGroup,
            nodeId,
            args.DeviceIdentifier,
            SparkplugMessageType.DeviceBirth,
            args.Metrics.ToArray()
        ));
    }
    #endregion

    #region Death
    private async Task OnNDeathReceivedAsync(SparkplugBase<Metric>.NodeDeathEventArgs args)
    {
        _logger.LogInformation($"{nameof(SparkplugEventListener)}.{nameof(OnNDeathReceivedAsync)}: Processing a NDEATH from node {args.ThingId}.");

        string assetGroup = args.GroupIdentifier;
        string nodeId = args.EdgeNodeIdentifier;
        
        _mqttMessageReceived.OnMessageReceived(new MqttSparkplugMessage
        (
            args.ThingId,
            assetGroup,
            nodeId,
            null,
            SparkplugMessageType.NodeDeath,
            []
        ));
    }

    private async Task OnDDeathReceivedAsync(SparkplugBase<Metric>.DeviceEventArgs args)
    {
        _logger.LogInformation($"{nameof(SparkplugEventListener)}.{nameof(OnDDeathReceivedAsync)}: Processing a DDEATH from device {args.ThingId}.");

        string assetGroup = args.GroupIdentifier;
        string nodeId = args.EdgeNodeIdentifier;

        _mqttMessageReceived.OnMessageReceived(new MqttSparkplugMessage
        (
            args.ThingId,
            assetGroup,
            nodeId,
            args.DeviceIdentifier,
            SparkplugMessageType.DeviceDeath,
            []
        ));
    }
    #endregion

    #region Data
    private async Task OnNDataReceivedAsync(SparkplugApplicationBase<Metric>.NodeDataEventArgs args)
    {
        _logger.LogInformation($"{nameof(SparkplugEventListener)}.{nameof(OnNDataReceivedAsync)}: Processing a NDATA from node {args.ThingId}.");

        string assetGroup = args.GroupIdentifier;
        string nodeId = args.EdgeNodeIdentifier;

        _mqttMessageReceived.OnMessageReceived(new MqttSparkplugMessage
        (
            args.ThingId,
            assetGroup,
            nodeId,
            null,
            SparkplugMessageType.DeviceBirth,
            args.Metrics.ToArray()
        ));
    }

    private async Task OnDDataReceivedAsync(SparkplugApplicationBase<Metric>.DeviceDataEventArgs args)
    {
        _logger.LogInformation($"{nameof(SparkplugEventListener)}.{nameof(OnDDataReceivedAsync)}: Processing a DDATA from device {args.ThingId}.");

        string assetGroup = args.GroupIdentifier;
        string nodeId = args.EdgeNodeIdentifier;

        _mqttMessageReceived.OnMessageReceived(new MqttSparkplugMessage
        (
            args.ThingId,
            assetGroup,
            nodeId,
            args.DeviceIdentifier,
            SparkplugMessageType.DeviceData,
            args.Metrics.ToArray()
        ));
    }
    #endregion

    #region Connectivity
    private async Task OnDisconnectedAsync(SparkplugBase<Metric>.SparkplugEventArgs args)
    {
        _logger.LogInformation($"{nameof(MqttSparkplugSubscriberMock)}.{nameof(OnDisconnectedAsync)}: The application disconnected.");
    }

    private async Task OnConnectedAsync(SparkplugBase<Metric>.SparkplugEventArgs args)
    {
        _logger.LogInformation($"{nameof(MqttSparkplugSubscriberMock)}.{nameof(OnConnectedAsync)}: The application connected to MQTT successfully...");
    }
    #endregion
}

public interface IMqttMessageReceived
{
    void OnMessageReceived(MqttSparkplugMessage message);
}

public class MqttSparkplugQueueMessage : IMqttMessageReceived, IMqttMessageReceivedProvider, IDisposable
{
    private readonly object _lockObject = new();
    private Queue<MqttSparkplugMessage> _messages = new();

    public void ClearMessages()
    {
        lock (_lockObject)
        {
            _messages.Clear();
        }
    }

    public Queue<MqttSparkplugMessage> GetMessagesReceived()
    {
        return new Queue<MqttSparkplugMessage>(_messages);
    }

    public void OnMessageReceived(MqttSparkplugMessage message)
    {
        lock (_lockObject)
        {
            _messages.Enqueue(message);
        }
    }

    public void Dispose()
    {
        lock (_lockObject)
        {
            _messages.Clear();
            _messages = null!;
        }
    }    
}

public interface IMqttMessageReceivedProvider
{
    public Queue<MqttSparkplugMessage> GetMessagesReceived();

    public void ClearMessages();
}

public record MqttSparkplugMessage
(
    string ThingId,
    string AssetGroup,
    string NodeId,
    string? DeviceIdentifier,
    SparkplugMessageType MessageType,
    Metric[] Metrics
);

public interface IMqttSparkplugSubscriberMock
{
    Task StartAsync();
    Task StopAsync();
}