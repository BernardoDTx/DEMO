using DTx.Base.Common.Misc;
using R2UT.IoT.Ingestor.Configs;
using System.Threading.Channels;
using R2UT.SparkplugNet.Core.Data;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using R2UT.SparkplugNet.Core.Common;
using R2UT.SparkplugNet.VersionB.Data;
using R2UT.SparkplugNet.Core.Interfaces;
using R2UT.IoT.Ingestor.Entities.Common;
using R2UT.SparkplugNet.Core.Enumerations;
using R2UT.IoT.Ingestor.Entities.SparkplugApp.Publishers;
using R2UT.IoT.Ingestor.Entities.SparkplugApp.Subscribers;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;

namespace R2UT.IoT.Ingestor.Entities.Processors;

public class InfluxDBMetricsFlusher : BackgroundService
{
    public InfluxDBMetricsFlusher
    (
        ILogger<InfluxDBMetricsFlusher> logger,
        BufferSettings bufferSettings,
        IInfluxDBService influxDBService,
        Channel<ThingsDataReceived> channel,
        IKnownDeviceMetricsDatabase database,
        InconsistentThingEventHandler inconsistentThingEventHandler
    )
    {
        _logger = logger;
        _channel = channel;
        _bufferSettings = bufferSettings;
        _influxDBService = influxDBService;
        _database = database;
        _inconsistentThingEventHandler = inconsistentThingEventHandler;
        _flushInterval = TimeSpan.FromMilliseconds(_bufferSettings.BufferMaxTimeMs);
    }

    private const string DeviceControlRebirthMetricName = "Device Control/Rebirth";
    private const string PhysicalDeviceNameMetricNameIdentifier = "Properties/ProtocolName";
    private const string NotApplicable = "N/A";
    private readonly TimeSpan _flushInterval;
    private readonly BufferSettings _bufferSettings;
    private DateTime _lastFlushTime = DateTime.UtcNow;
    private readonly IInfluxDBService _influxDBService;
    private readonly Channel<ThingsDataReceived> _channel;
    private readonly IKnownDeviceMetricsDatabase _database;
    private List<InsertDeviceParams> _deviceParamsList = [];
    private readonly ILogger<InfluxDBMetricsFlusher> _logger;
    private readonly InconsistentThingEventHandler _inconsistentThingEventHandler;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Task<bool>? waitForDataTask = null;
        Task? delayTask = null;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                waitForDataTask ??= _channel.Reader.WaitToReadAsync(stoppingToken).AsTask();
                delayTask ??= Task.Delay(_flushInterval, stoppingToken);

                var completedTask = await Task.WhenAny(waitForDataTask, delayTask);

                if (completedTask == waitForDataTask)
                {
                    waitForDataTask = null;
                    while (_channel.Reader.TryRead(out var thingData))
                    {
                        if (thingData.MessageType == SparkplugMessageType.DeviceBirth && !await InsertMetricsInDBAsync(thingData))
                        {
                            await FlushBufferAsync();
                            continue;
                        }

                        await HandleThingDataAsync(thingData);
                    }
                }
                else if (completedTask == delayTask)
                {
                    delayTask = null;
                }

                await FlushBufferAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(InfluxDBMetricsFlusher)}.{nameof(ExecuteAsync)}: An error occurred while processing data.");

                waitForDataTask = null;
                delayTask = null;

                await FlushBufferAsync();
            }
        }
    }

    private async Task FlushBufferAsync()
    {
        var now = DateTimeProvider.Instance.DateTimeNowWithTimeZone();
        bool sizeExceeded = _deviceParamsList.Count >= _bufferSettings.BufferMessageSize;
        bool timeExceeded = now - _lastFlushTime >= _flushInterval;

        if (sizeExceeded || (timeExceeded && _deviceParamsList.Count > 0))
        {
            var opResult = await _influxDBService.WritePointsAsync(_deviceParamsList);

            if (opResult.HasErrors)
            {
                _logger.LogError(string.Join("\n", opResult.Errors.Select(x => x.PublicDescription)));

                return;
            }

            _logger.LogInformation($"{nameof(InfluxDBMetricsFlusher)}.{nameof(FlushBufferAsync)}: Sending {_deviceParamsList.Count} points to influxDB. Flushed buffer to InfluxDB.");

            _deviceParamsList.Clear();
            _lastFlushTime = now;
        }
        else
        {
            _logger.LogInformation($"{nameof(InfluxDBMetricsFlusher)}.{nameof(FlushBufferAsync)}: Buffer not flushed, conditions not met. Buffer Size: {_deviceParamsList.Count}, Time since last flush: {now - _lastFlushTime}");
        }
    }

    private async Task HandleThingDataAsync(ThingsDataReceived thingData)
    {
        List<DeviceMetricMap> deviceMetrics = [];
        InsertDeviceParams? dbirthMetricDefault = null;

        switch (thingData.MessageType)
        {
            case SparkplugMessageType.DeviceBirth:
                deviceMetrics = ExtractDeviceMetricMaps(thingData);
                dbirthMetricDefault = BuildInsertDeviceParamsFromMessageType(thingData.MessageType, thingData);
                break;

            case SparkplugMessageType.DeviceDeath:
                _deviceParamsList.Add(BuildInsertDeviceParamsFromMessageType(thingData.MessageType, thingData));
                return;

            case SparkplugMessageType.DeviceData:
                var dbMetricsOp = await _database!.GetDeviceMetricsAsync(thingData.ThingId);

                if (dbMetricsOp.HasErrors || dbMetricsOp.Result?.Count == 0)
                {
                    _logger.LogInformation($"{nameof(InfluxDBMetricsFlusher)}.{nameof(HandleThingDataAsync)}: No metrics found for ThingId {thingData.ThingId}.");

                    await TriggerInconsistentThingEventAsync(thingData);

                    return;
                }

                deviceMetrics = dbMetricsOp.Result!;
                break;

            default:
                return;
        }

        bool hasMetrics = false;

        foreach (var metricItem in thingData.Metrics)
        {
            if (!metricItem.Alias.HasValue) continue;

            var metricName = deviceMetrics.FirstOrDefault(x => x.Alias == metricItem.Alias)?.Name;

            if (metricName.IsNullOrEmpty())
            {
                _logger.LogWarning($"{nameof(InfluxDBMetricsFlusher)}.{nameof(HandleThingDataAsync)}: Metric with alias {metricItem.Alias} not found for ThingId {thingData.ThingId}.");

                await TriggerInconsistentThingEventAsync(thingData);

                continue;
            }

            if (DeviceControlRebirthMetricName.Equals(metricName, StringComparison.InvariantCultureIgnoreCase))
            {
                _logger.LogInformation($"{nameof(InfluxDBMetricsFlusher)}.{nameof(HandleThingDataAsync)}: Skipping Device Control/Rebirth metric for ThingId {thingData.ThingId}.");

                continue;
            }

            InsertDeviceParams deviceParams = Converter.ConvertToInsertDeviceParams
            (
                metricItem,
                thingData.AssetGroup,
                SparkplugThingHelpers.GetThingId(thingData.AssetGroup, thingData.NodeId, null),
                SparkplugThingHelpers.GetThingId(thingData.AssetGroup, thingData.NodeId, thingData.DeviceIdentifier),
                metricName!,
                SparkplugMessageType.DeviceData
            );

            _deviceParamsList.Add(deviceParams);

            hasMetrics = true;
        }

        if(hasMetrics && dbirthMetricDefault != null)
        {
            _deviceParamsList.Add(dbirthMetricDefault);
        }
    }

    private async Task<bool> InsertMetricsInDBAsync(ThingsDataReceived thingData)
    {
        List<DeviceMetricMap> deviceMetricMaps = ExtractDeviceMetricMaps(thingData);

        if (deviceMetricMaps.Count == 0)
        {
            await TriggerInconsistentThingEventAsync(thingData);

            return false;
        }

        var addMetricsOpResult = await _database!
            .AddDeviceMetricsAsync(deviceMetricMaps);

        if (addMetricsOpResult.HasErrors)
        {
            await TriggerInconsistentThingEventAsync(thingData);

            return false;
        }

        return true;
    }

    private static List<DeviceMetricMap> ExtractDeviceMetricMaps(ThingsDataReceived thingData)
    {
        Metric? physicalDeviceNameMetric = thingData.Metrics
            .FirstOrDefault(x => string.IsNullOrEmpty($"{x.Alias}") && PhysicalDeviceNameMetricNameIdentifier.Equals(x.Name, StringComparison.OrdinalIgnoreCase));

        string? physicalDeviceName = physicalDeviceNameMetric?.Value?.ToString();

        return [.. thingData.Metrics
            .Where(x => !string.IsNullOrEmpty($"{x.Alias}")
                && !x.Name.IsNullOrEmpty())
            .Select(metric => new DeviceMetricMap
            {
                ThingId = thingData.ThingId,
                Name = metric.Name,
                Alias = (ulong)metric.Alias!,
                PhysicalDeviceName = physicalDeviceName
            })
            .Distinct()];
    }

    private async Task TriggerInconsistentThingEventAsync(ThingsDataReceived thingData)
    {
        await _inconsistentThingEventHandler
            .FireInconsistentThingEventAsync
            (
                thingData.ThingId,
                thingData.NodeId,
                thingData.AssetGroup,
                thingData.DeviceIdentifier
            );
    }

    private static InsertDeviceParams BuildInsertDeviceParamsFromMessageType(SparkplugMessageType messageType, ThingsDataReceived thingData) =>
        new InsertDeviceParams
        (
            Measurement: Constants.DefaultMeasurementName,
            Field: NotApplicable,
            Value: NotApplicable,
            Alias: NotApplicable,
            AssetGroup: thingData.AssetGroup,
            Name: NotApplicable,
            NodeId: $"{thingData.AssetGroup.Split(':')[0]}:{thingData.AssetGroup}:{thingData.NodeId}",
            Thing: thingData.ThingId,
            Type: NotApplicable,
            MessageType: messageType.ToDescription()
        );
}
