using DAE.Authentication.Client.Resource;
using DAE.Authentication.Client.User;
using DAE.Authentication.Client.UserManager;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DAE.IoT.Integration.Tests.Common;
using DAE.IoT.Integration.Tests.Configs;
using DAE.IoT.Integration.Tests.Constants;
using DAE.IoT.Integration.Tests.Entities.Resources;
using DAE.IoT.Simulator.Client.Entities.SimulatorEntity;
using DTx.Base.Domain.Common;
using R2UT.SparkplugNet.Core.Interfaces;

namespace DAE.IoT.Integration.Tests.EndpointTests.InfluxDBTests.AggregatedDataTests;

[Collection("InfluxDBTests")]
[CollectionDefinition("InfluxDBTests", DisableParallelization = true)]
public class InfluxAggregatedTests
(
    IKnownDeviceMetricsDatabase knownDeviceMetricsDatabase,
    IUnitOfWork unitofWork,
    RegularUserConfig regularUserConfig,
    IUserPermissionManager<KCTestHelperBase> userPermissionManager,
    IResourceManager<KCTestHelperBase> resourceClient,
    IUserManager<UserManagerClient> userManager,
    IInfluxDBService influxService,
    ISimulatorClient<SimulatorClientInstance1> simulatorInstance1,
    ISimulatorClient<SimulatorClientInstance2> simulatorInstance2,
    ISimulatorClient<SimulatorClientInstance3> simulatorInstance3,
    ISimulatorClient<SimulatorClientInstance4> simulatorInstance4,
    IDittoClient<DittoSuperAdminClient> dittoSuperAdminClient
)
    : ApiCall
    (
        unitofWork,
        regularUserConfig,
        userPermissionManager,
        userManager,
        resourceClient,
        influxService,
        dittoSuperAdminClient
    )
{
    private readonly IKnownDeviceMetricsDatabase _knownDeviceMetricsDatabase = knownDeviceMetricsDatabase;
    private readonly IInfluxDBService _influxService = influxService;
    private readonly ISimulatorClient<SimulatorClientInstance1> _simulatorInstance1 = simulatorInstance1;
    private readonly ISimulatorClient<SimulatorClientInstance2> _simulatorInstance2 = simulatorInstance2;
    private readonly ISimulatorClient<SimulatorClientInstance3> _simulatorInstance3 = simulatorInstance3;
    private readonly ISimulatorClient<SimulatorClientInstance4> _simulatorInstance4 = simulatorInstance4;
    private readonly int _networkDelayToInflux = Delay.networInfluxDelay;
    private const string _dateTimeFormat = DatetimeFormat.datetimeFormat;
    private const string _timeseriesNamespace = "history";
    private readonly string _undefined = "N/A";

    [Theory, CleanUpInfluxDB]
    [InlineData("mean", "2s", "1s", 10)]
    [InlineData("max", "2s", "1s", 12)]
    [InlineData("min", "2s", "1s", 13)]
    public async Task AggregationShouldBeConstant_ForCertainFunctions_IfOnlyOneValueIsSent(string aggregation, string window, string precision, double constantToSend)
    {
        // Arrange 
        var deviceNamespace = Device.Namespace;
        var device = Device.SR_R1_D2;
        var devices = new List<(string deviceId, List<(object, string)> values)>
        {
            (device, new List<(object, string)> { (constantToSend, "Temperature"), (constantToSend, "Temperature"), (constantToSend, "Temperature"), (constantToSend, "Temperature") }),
            (device, new List<(object, string)> { (constantToSend, "Humidity"), (constantToSend, "Humidity"), (constantToSend, "Humidity"), (constantToSend, "Humidity") }),
        };
        int numberOfMetricsToSendBeforeFrom = 2;

        (DateTime from, DateTime to) = await SimulateMetricsToInflux(devices, numberOfMetricsToSendBeforeFrom);

        await Task.Delay(_networkDelayToInflux);

        var aggParams = Setup_InfluxDataAggregationParams(deviceNamespace, device, from, aggregation, window, to: to, precision: precision);

        // Act
        var opResult = await _influxService.QueryHistoryDataWithAggregationOperationsAsync(aggParams);
        opResult.ShouldBeSuccess();

        // Assert
        foreach (var record in opResult.Result!)
        {
            Assert.Equal(constantToSend, Convert.ToDouble(record.Value));
        }
    }

    [Fact, CleanUpInfluxDB, CleanUpDeviceMetricMapDB]
    public async Task AggregateBooleanMetrics_ShouldReturnEmptyList()
    {
        // Arrange 
        var deviceNamespace = Device.Namespace;
        var aggregation = "mean";
        var window = "5s";
        var device = Device.SR_R1_D2;
        var devices = new List<(string deviceId, List<(object, string)> values)>
        {
            (device, new List<(object, string)> { (true, "IsRecording"), (false, "IsRecording"), (false, "IsRecording"), (true, "IsRecording") }),
            (device, new List<(object, string)> { (true, "IsDetectingMovement"), (true, "IsDetectingMovement"), (true, "IsDetectingMovement"), (false, "IsDetectingMovement") }),
        };
        int numberOfMetricsToSendBeforeFrom = 2;

        (DateTime from, DateTime to) = await SimulateMetricsToInflux(devices, numberOfMetricsToSendBeforeFrom);

        await Task.Delay(_networkDelayToInflux);

        var aggParams = Setup_InfluxDataAggregationParams(deviceNamespace, device, from, aggregation, window, to: to);

        // Act
        var opResult = await _influxService.QueryHistoryDataWithAggregationOperationsAsync(aggParams);
        opResult.ShouldBeSuccess();

        // Assert
        Assert.Empty(opResult.Result!);
    }
    
    [Fact, CleanUpInfluxDB, CleanUpDeviceMetricMapDB]
    public async Task AggregatieDeathInterval_ShouldReturnEmptyList()
    {
        // Arrange 
        var deviceNamespace = Device.Namespace;
        var aggregation = "mean";
        var window = "5s";
        var device = Device.SR_R1_D2;
        var devices = new List<(string deviceId, List<(object, string)> values)>
        {
            (device, new List<(object, string)> { (10, "Temperature") }),
            (device, new List<(object, string)> { (20, "Humidity") }),
        };
        int numberOfMetricsToSendBeforeFrom = 1;

        (DateTime from, DateTime to) = await SimulateMetricsToInflux(devices, numberOfMetricsToSendBeforeFrom, interpolateDeathBeforeFrom: true);

        await Task.Delay(_networkDelayToInflux);

        var aggParams = Setup_InfluxDataAggregationParams(deviceNamespace, device, from, aggregation, window, to: to);

        // Act
        var opResult = await _influxService.QueryHistoryDataWithAggregationOperationsAsync(aggParams);
        opResult.ShouldBeSuccess();

        // Assert
        Assert.Empty(opResult.Result!);
    }

    [Theory, CleanUpInfluxDB]
    [InlineData("mean", "2s", "1s")]
    public async Task AggregationShouldReturnUndefinedForAPointThatHasNoPreviousValue(string aggregation, string window, string precision = "1s")
    {
        // Arrange 
        bool interpolateDeathBeforeFrom = true;
        int delayBetweenSimulationsInMs = 5000;
        var deviceNamespace = Device.Namespace;
        var device = Device.SR_R1_D2;
        var devices = new List<(string deviceId, List<(object, string)> values)>
        {
            (device, new List<(object, string)> { (20, "Temperature"), (21, "Temperature"), (22, "Temperature"), (23, "Temperature") }),
            (device, new List<(object, string)> { (10, "Humidity"), (11, "Humidity"), (12, "Humidity"), (13, "Humidity") }),
        };
        int numberOfMetricsToSendBeforeFrom = 2;

        (DateTime from, DateTime to) = await SimulateMetricsToInflux(devices, numberOfMetricsToSendBeforeFrom, interpolateDeathBeforeFrom, delayBetweenSimulationsInMs: delayBetweenSimulationsInMs);

        await Task.Delay(_networkDelayToInflux);

        var aggParams = Setup_InfluxDataAggregationParams(deviceNamespace, device, from, aggregation, window, to: to, precision: precision);

        // Act
        var opResult = await _influxService.QueryHistoryDataWithAggregationOperationsAsync(aggParams);
        opResult.ShouldBeSuccess();

        // Assert
        var getFirstRecord = opResult.Result!.FirstOrDefault(m => m.Name == "Temperature");
        Assert.NotNull(getFirstRecord);
        Assert.Equal(_undefined, getFirstRecord.Value);
    }

    private async Task<(DateTime, DateTime)> SimulateMetricsToInflux(
        List<(string deviceId, List<(object, string)> values)> devices,
        int initialMetricsCount,
        bool interpolateDeathBeforeFrom = false,
        bool interpolateDeathAfterFrom = false,
        int delayBetweenSimulationsInMs = 5000)
    {
        // Populate metric maps for all devices
        await PopulateMetricMapsAsync(devices);

        // Track which devices already had "death" simulated
        var processedDevicesBeforeFrom = new HashSet<string>();
        var processedDevicesAfterFrom = new HashSet<string>();

        // Send the first N metrics for each device
        await SendMetricsBeforeStartAsync(devices, initialMetricsCount, delayBetweenSimulationsInMs);

        await InterpolateDeathEventsAsync(devices, delayBetweenSimulationsInMs, processedDevicesBeforeFrom, interpolateDeathBeforeFrom);

        // Set 'from' after sending the first N metrics
        DateTime from = DateTime.UtcNow;
        await Task.Delay(delayBetweenSimulationsInMs);

        // Send remaining metrics
        await SendMetricsAfterStartAsync(devices, initialMetricsCount, delayBetweenSimulationsInMs, processedDevicesAfterFrom, interpolateDeathAfterFrom);

        DateTime to = DateTime.UtcNow;

        return (from, to);
    }

    private async Task InterpolateDeathEventsAsync(List<(string deviceId, List<(object, string)> values)> devices, int delayBetweenSimulationsInMs, HashSet<string> processedDevices, bool interpolateDeath)
    {
        foreach (var (deviceId, _) in devices)
        {
            if (interpolateDeath && processedDevices.Add(deviceId))
            {
                // Only runs once per unique deviceId
                await SimulateDeathToInfluxAsync(deviceId);
                await SimulateBirthToInfluxAsync(deviceId);
                await Task.Delay(delayBetweenSimulationsInMs);
            }
        }
    }

    private async Task SendMetricsBeforeStartAsync(List<(string deviceId, List<(object, string)> values)> devices, int initialMetricsCount, int delayBetweenSimulationsInMs)
    {
        foreach (var (deviceId, values) in devices)
        {
            for (int i = 0; i < Math.Min(initialMetricsCount, values.Count); i++)
            {
                var (value, metric) = values[i];

                await SimulateMetricsToInfluxAsync(deviceId, value, metric);

                await Task.Delay(delayBetweenSimulationsInMs);
            }
        }
    }

    private async Task SendMetricsAfterStartAsync(List<(string deviceId, List<(object, string)> values)> devices, int initialMetricsCount, int delayBetweenSimulationsInMs, HashSet<string> processedDevices, bool interpolateDeath)
    {
        foreach (var (deviceId, values) in devices)
        {
            for (int i = initialMetricsCount; i < values.Count; i++)
            {
                var (value, metric) = values[i];

                await SimulateMetricsToInfluxAsync(deviceId, value, metric);

                await Task.Delay(delayBetweenSimulationsInMs);
            }

            await InterpolateDeathEventsAsync(devices, delayBetweenSimulationsInMs, processedDevices, interpolateDeath);
        }
    }

    private async Task PopulateMetricMapsAsync(List<(string deviceId, List<(object, string)> values)> devices)
    {
        foreach (var (deviceId, _) in devices)
        {
            var thingId = $"{Device.Namespace}:{deviceId.Replace('-', ':')}";
            var populateResult = await DeviceMetricMapper.PopulateDeviceMetricMapAsync(thingId, _knownDeviceMetricsDatabase);
            populateResult.ShouldBeSuccess();
        }
    }

    private async Task SimulateMetricsToInfluxAsync(string deviceId, object value, string metric)
    {
        if (deviceId == Device.SR_R1_D2)
            (await _simulatorInstance1.SimulateDeviceDataAsync(deviceId, GenerateDeviceData(value, metric))).ShouldBeSuccess();
        else if (deviceId == Device.SR_R2_D2)
            (await _simulatorInstance2.SimulateDeviceDataAsync(deviceId, GenerateDeviceData(value, metric))).ShouldBeSuccess();
        else if (deviceId == Device.TR_R1_D2)
            (await _simulatorInstance3.SimulateDeviceDataAsync(deviceId, GenerateDeviceData(value, metric))).ShouldBeSuccess();
        else if (deviceId == Device.TR_R2_D2)
            (await _simulatorInstance4.SimulateDeviceDataAsync(deviceId, GenerateDeviceData(value, metric))).ShouldBeSuccess();
        else
            throw new ArgumentException($"Unknown deviceId: {deviceId}");
    }

    private async Task SimulateDeathToInfluxAsync(string deviceId)
    {
        await SimulateMessageToInfluxAsync(deviceId, MessageType.DDEATH);
    }

    private async Task SimulateBirthToInfluxAsync(string deviceId)
    {
        await SimulateMessageToInfluxAsync(deviceId, MessageType.DBIRTH);
    }

    private async Task SimulateMessageToInfluxAsync(string deviceId, string messageType)
    {
        (await _influxService.InsertAnyPointAsync(new List<(string name, string value)>
        {
            ("Field", _undefined),
            ("Value", _undefined),
            ("alias", _undefined),
            ("group", $"{deviceId.Split('-')[0]}"),
            ("messageType", messageType),
            ("name", _undefined),
            ("nodeId", $"{Device.Namespace}:{deviceId.Split('-')[0]}:{deviceId.Split('-')[1]}"),
            ("thing", $"{Device.Namespace}:{deviceId.Replace('-', ':')}"),
            ("type", _undefined)
        }))
        .ShouldBeSuccess();
    }

    private static Dictionary<string, object> GenerateDeviceData(object value, string metric)
    {
        return new Dictionary<string, object>
        {
            { metric, value }
        };
    }

    private static InfluxDataAggregationParams Setup_InfluxDataAggregationParams(
        string deviceNamespace,
        string device,
        DateTime from,
        string aggregation,
        string window,
        string? precision = null,
        DateTime? to = null,
        int? limit = null,
        string name = "",
        string sort = "asc")
    {
        return new InfluxDataAggregationParams
        (
            ThingId: $"{deviceNamespace}:{device.Replace('-', ':')}",
            Aggregation: aggregation,
            Window: window,
            Precision: precision,
            IsWeightedOperation: aggregation.Equals("sum", StringComparison.OrdinalIgnoreCase) || aggregation.Equals("count", StringComparison.OrdinalIgnoreCase) ? false : true,
            From: from.ToString(_dateTimeFormat),
            To: to?.ToString(_dateTimeFormat),
            TimeseriesNamespace: _timeseriesNamespace,
            Limit: limit,
            Sort: sort,
            Name: name
        );
    }
}