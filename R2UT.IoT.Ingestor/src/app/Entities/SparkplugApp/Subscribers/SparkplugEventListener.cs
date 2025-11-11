using System.Threading.Channels;
using DTx.Base.Common.Misc;
using Microsoft.Extensions.Logging;
using R2UT.IoT.Ingestor.Entities.SparkplugApp.Publishers;
using R2UT.IoT.Ingestor.Entities.SparkplugApp.Subscribers.Interfaces;
using R2UT.SparkplugNet.Core;
using R2UT.SparkplugNet.Core.Application;
using R2UT.SparkplugNet.Core.Enumerations;
using R2UT.SparkplugNet.VersionB;
using R2UT.SparkplugNet.VersionB.Data;

namespace R2UT.IoT.Ingestor.Entities.SparkplugApp.Subscribers;

public class SparkplugEventListener : ISparkplugEventListener
{
    private readonly SparkplugApplication _application;
    private readonly ILogger<SparkplugEventListener> _logger;
    private readonly Channel<ThingsDataReceived> _channelData;
    private readonly SparkplugApplicationOptions _applicationOptions;

    public SparkplugEventListener
    (
        SparkplugApplication application,
        Channel<ThingsDataReceived> channel,
        ILogger<SparkplugEventListener> logger,
        SparkplugApplicationOptions applicationOptions)
    {
        _logger = logger;
        _channelData = channel;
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
        #endregion
    }

    public async Task StartListeningAsync()
    {
        _logger.LogInformation("Starting application...");

        await _application.Start(_applicationOptions);

        _logger.LogInformation("Application started...");
    }

    public async Task OnInconsistentThingReceivedAsync(InconsistentThingEventArgs args)
    {
        _logger.LogInformation($"{nameof(SparkplugEventListener)}.{nameof(OnInconsistentThingReceivedAsync)}: Processing an inconsistent device event from device {args.ThingId}.");

        await HandleRebirthAsync(args.AssetGroup, args.NodeId, args.DeviceIdentifier);
    }

    #region Birth
    private Task OnNBirthReceivedAsync(SparkplugBase<Metric>.NodeBirthEventArgs args) => Task.CompletedTask;

    private async Task OnDBirthReceivedAsync(SparkplugBase<Metric>.DeviceBirthEventArgs args)
    {
        _logger.LogInformation($"{nameof(SparkplugEventListener)}.{nameof(OnDBirthReceivedAsync)}: Processing a DBIRTH from device {args.ThingId}.");

        RebirthStore.RemoveKey(args.ThingId);

        await SendDataToChannelAsync([.. args.Metrics], args.ThingId, args.GroupIdentifier, args.EdgeNodeIdentifier, args.DeviceIdentifier, SparkplugMessageType.DeviceBirth);
    }
    #endregion

    #region Death
    private Task OnNDeathReceivedAsync(SparkplugBase<Metric>.NodeDeathEventArgs args) => Task.CompletedTask;

    private async Task OnDDeathReceivedAsync(SparkplugBase<Metric>.DeviceEventArgs args)
    {
        _logger.LogInformation($"{nameof(SparkplugEventListener)}.{nameof(OnDDeathReceivedAsync)}: Processing a DDEATH from device {args.ThingId}.");

        RebirthStore.RemoveKey(args.ThingId);

        await _application.KnownMetricsStorage.Database!.RemoveDeviceMetricsAsync(x => x.ThingId == args.ThingId);

        await SendDataToChannelAsync([], args.ThingId, args.GroupIdentifier, args.EdgeNodeIdentifier, args.DeviceIdentifier, SparkplugMessageType.DeviceDeath);

    }
    #endregion

    #region Data
    private Task OnNDataReceivedAsync(SparkplugApplicationBase<Metric>.NodeDataEventArgs args) => Task.CompletedTask;

    private async Task OnDDataReceivedAsync(SparkplugApplicationBase<Metric>.DeviceDataEventArgs args)
    {
        _logger.LogInformation($"{nameof(SparkplugEventListener)}.{nameof(OnDDataReceivedAsync)}: Processing a DDATA from device {args.ThingId}.");

        await SendDataToChannelAsync([.. args.Metrics], args.ThingId, args.GroupIdentifier, args.EdgeNodeIdentifier, args.DeviceIdentifier);
    }
    #endregion

    #region Connectivity
    private async Task OnDisconnectedAsync(SparkplugBase<Metric>.SparkplugEventArgs args)
    {
        try
        {
            await RestartApplicationAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(SparkplugEventListener)}.{nameof(OnDisconnectedAsync)}: Failed to Restart Application. An error occurred while trying to restart the application. {ex.Message}");

            await RestartApplicationAsync();
        }
        finally
        {
            var appIsRunning = _application.IsRunning;
            _logger.LogInformation($"{nameof(SparkplugEventListener)}.{nameof(OnDisconnectedAsync)}: The application is running: {appIsRunning}");
        }
    }

    private async Task RestartApplicationAsync()
    {
        _application.IsDisconnected();

        _logger.LogInformation("The application disconnected to MQTT and will try to reconnect in a few seconds.");

        await Task.Delay(_applicationOptions.ReconnectInterval);

        await StartListeningAsync();
    }

    private async Task OnConnectedAsync(SparkplugBase<Metric>.SparkplugEventArgs args)
    {
        _logger.LogInformation($"{nameof(SparkplugEventListener)}.{nameof(OnConnectedAsync)}: The application connected to MQTT successfully...");

        await _application.KnownMetricsStorage.Database!.ClearStorageAsync();
    }
    #endregion

    #region Helpers
    private async Task SendDataToChannelAsync(List<Metric> metrics, string thingId, string assetGroup, string nodeId, string? deviceIdentifier = null, SparkplugMessageType messageType = SparkplugMessageType.DeviceData)
    {
        await _channelData.Writer.WriteAsync(new ThingsDataReceived(metrics, thingId, assetGroup, nodeId, messageType, deviceIdentifier));
    }

    private async Task HandleRebirthAsync(string assetGroup, string nodeId, string? deviceIdentifier)
    {
        try
        {
            if (deviceIdentifier.IsNullOrEmpty())
            {
                await _application.HandleNodeRebirthAsync(assetGroup, nodeId);

                return;
            }

            await _application.HandleDeviceRebirthAsync(assetGroup, nodeId, deviceIdentifier!);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(SparkplugEventListener)}.{nameof(HandleRebirthAsync)}: Failed to handle rebirth.");
        }
    }
    #endregion
}
