using DAE.Authentication.Client.Resource;
using DAE.Authentication.Client.User;
using DAE.Authentication.Client.UserManager;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DAE.IoT.Integration.Tests.Builders.Points;
using DAE.IoT.Integration.Tests.Common;
using DAE.IoT.Integration.Tests.Configs;
using DAE.IoT.Integration.Tests.Constants;
using DAE.IoT.Integration.Tests.Entities.Resources;
using DAE.IoT.Simulator.Client.Entities.SimulatorEntity;
using DTx.Base.Domain.Common;
using R2UT.SparkplugNet.Core.Interfaces;

namespace DAE.IoT.Integration.Tests.EndpointTests.InfluxDBTests.HistoryDataTests;

[Collection("InfluxDBTests")]
[CollectionDefinition("InfluxDBTests", DisableParallelization = true)]
public class InfluxTasksTests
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
    private readonly string _dateTimeFormat = DatetimeFormat.datetimeFormat;
    private readonly string _timeseriesNamespace = "history";
    private string[] _metrics = { "Humidity", "Temperature", "Wind Force", "Brightness" };
    private string[] _booleanMetrics = { "IsRecording", "IsDetectingMovement" };

    [Theory, CleanUpInfluxDB, CleanUpDeviceMetricMapDB]
    [InlineData(3)]
    public async Task SendNValuesPerMetricToInflux_ShouldReturnTheCorrectNumberOfMetrics__FilteredByMetric_IncludingDeathAndBirth(int numberOfValuesPerMetric)
    {
        //Arrange
        var from = DateTime.UtcNow;
        var device = Device.SR_R1_D2;
        var deviceNamespace = Device.Namespace;
        var name = _metrics[0];
        var histParams = Setup_InfluxHistoryParams(deviceNamespace, device, from, name: name);
        var expectedNumberOfMetrics = 2 + numberOfValuesPerMetric;

        await SimulateDeathToInflux(device);
        await SimulateBirthToInflux(device);
        await SimulateMetricsToInfluxFromASingleDevice(device, numberOfValuesPerMetric);

        await Task.Delay(_networkDelayToInflux);

        //Act
        var opResult = await _influxService.QueryHistoryDataAsync(histParams);
        opResult.ShouldBeSuccess();

        //Assert
        Assert.True(opResult.Result!.Metrics.Count == expectedNumberOfMetrics);
    }

    [Theory, CleanUpInfluxDB, CleanUpDeviceMetricMapDB]
    [InlineData(3)]
    public async Task SendNValuesPerMetricToInflux_ShouldReturnTheCorrectNumberOfMetrics_IncludingDeathAndBirth(int numberOfValuesPerMetric)
    {
        //Arrange
        var from = DateTime.UtcNow;
        var device = Device.SR_R1_D2;
        var deviceNamespace = Device.Namespace;
        var histParams = Setup_InfluxHistoryParams(deviceNamespace, device, from);
        var expectedNumberOfMetrics = 2 + numberOfValuesPerMetric * _metrics.Length;

        await SimulateDeathToInflux(device);
        await SimulateBirthToInflux(device);
        await SimulateMetricsToInfluxFromASingleDevice(device, numberOfValuesPerMetric);

        await Task.Delay(_networkDelayToInflux);

        //Act
        var opResult = await _influxService.QueryHistoryDataAsync(histParams);
        opResult.ShouldBeSuccess();

        //Assert
        Assert.True(opResult.Result!.Metrics.Count == expectedNumberOfMetrics);
    }

    [Theory, CleanUpInfluxDB, CleanUpDeviceMetricMapDB]
    [InlineData(2, 3)]
    [InlineData(4, 3)]
    public async Task SendNValuesPerMetricToInflux_FilteredByMetric_ShouldReturnAtMost_NxLimit_Values(int limit, int numberOfValuesPerMetric)
    {
        //Arrange
        var from = DateTime.UtcNow;
        var device = Device.SR_R1_D2;
        var deviceNamespace = Device.Namespace;
        var name = _metrics[0];
        var histParams = Setup_InfluxHistoryParams(deviceNamespace, device, from, limit, name);

        await SimulateMetricsToInfluxFromASingleDevice(device, numberOfValuesPerMetric);

        await Task.Delay(_networkDelayToInflux);

        //Act
        var opResult = await _influxService.QueryHistoryDataAsync(histParams);
        opResult.ShouldBeSuccess();

        //Assert
        Assert.True(opResult.Result!.Metrics.Count <= limit);
    }

    [Theory, CleanUpInfluxDB, CleanUpDeviceMetricMapDB]
    [InlineData(2, 3)]
    [InlineData(4, 3)]
    public async Task SendNValuesPerMetricToInflux_ShouldReturnAtMost_NxLimit_Values(int limit, int numberOfValuesPerMetric)
    {
        //Arrange
        var from = DateTime.UtcNow;
        var device = Device.SR_R1_D2;
        var deviceNamespace = Device.Namespace;
        var histParams = Setup_InfluxHistoryParams(deviceNamespace, device, from, limit);
        var maxNumberOfMetricsRetrieved = limit * _metrics.Length;

        await SimulateMetricsToInfluxFromASingleDevice(device, numberOfValuesPerMetric);

        await Task.Delay(_networkDelayToInflux);

        //Act
        var opResult = await _influxService.QueryHistoryDataAsync(histParams);
        opResult.ShouldBeSuccess();

        //Assert
        Assert.True(opResult.Result!.Metrics.Count <= maxNumberOfMetricsRetrieved);
    }

    private async Task SimulateMetricsToInfluxFromASingleDevice(string device, int numberOfValuesPerMetric, bool onlyBooleanMetrics = false)
    {
        var thingId_SR_R1_D2 = $"{Device.Namespace}:{Device.SR_R1_D2.Replace('-', ':')}";

        var populateDBResult = await DeviceMetricMapper.PopulateDeviceMetricMapAsync(thingId_SR_R1_D2, _knownDeviceMetricsDatabase);
        populateDBResult.ShouldBeSuccess();

        var metricsToIterate = onlyBooleanMetrics ? _booleanMetrics : _metrics;
        object value = onlyBooleanMetrics ? true : 10;

        foreach (var metric in metricsToIterate)
        {
            for (int i = 0; i < numberOfValuesPerMetric; i++)
            {
                var simulateDeviceOpResult = await _simulatorInstance1.SimulateDeviceDataAsync(device, GenerateDeviceData(metric, value));
                simulateDeviceOpResult.ShouldBeSuccess();
            }
        }
    }

    private Dictionary<string, object> GenerateDeviceData(string metric, object value)
    {
        return new Dictionary<string, object>
        {
            { metric, value }
        };
    }

    private InfluxHistoryParams Setup_InfluxHistoryParams(string deviceNamespace, string device, DateTime from, int limit = 1000, string name = "", string sort = "asc")
    {
        return new InfluxHistoryParams
        (
            ThingId: $"{deviceNamespace}:{device.Replace('-', ':')}",
            From: from.ToString(_dateTimeFormat),
            To: null,
            TimeseriesNamespace: _timeseriesNamespace,
            Limit: limit,
            Sort: sort,
            Name: name
        );
    }

    private async Task SimulateBirthToInflux(string deviceId)
    {
        (await _influxService.InsertAnyPointAsync(InfluxPointBuilder.BuildBirthPoint(deviceId))).ShouldBeSuccess();
    }

    private async Task SimulateDeathToInflux(string deviceId)
    {
        (await _influxService.InsertAnyPointAsync(InfluxPointBuilder.BuildDeathPoint(deviceId))).ShouldBeSuccess();
    }
}