using DAE.Authentication.Client.Resource;
using DAE.Authentication.Client.User;
using DAE.Authentication.Client.UserManager;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Results;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DAE.IoT.Integration.Tests.Common;
using DAE.IoT.Integration.Tests.Configs;
using DAE.IoT.Integration.Tests.Constants;
using DAE.IoT.Integration.Tests.Entities.Resources;
using DAE.IoT.Simulator.Client.Entities.SimulatorEntity;
using DTx.Base.Common.OperationResultBase;
using DTx.Base.Domain.Common;
using R2UT.SparkplugNet.Core.Data;
using R2UT.SparkplugNet.Core.Enumerations;
using R2UT.SparkplugNet.Core.Interfaces;
using R2UT.SparkplugNet.VersionB.Data;
using Xunit.Abstractions;
using Metric = R2UT.SparkplugNet.VersionB.Data.Metric;

namespace DAE.IoT.Integration.Tests.EndpointTests.InfluxDBTests.IngestorTests;

[Collection("InfluxDBTests")]
[CollectionDefinition("InfluxDBTests", DisableParallelization = true)]
public class IngestorTests
(
    IKnownDeviceMetricsDatabase knownDeviceMetricsDatabase,
    IMqttSparkplugSubscriberMock mqttSparkplugSubscriberMock,
    IMqttMessageReceivedProvider mqttMessageReceivedProvider,
    IUnitOfWork unitofWork,
    RegularUserConfig regularUserConfig,
    IUserPermissionManager<KCTestHelperBase> userPermissionManager,
    IUserManager<UserManagerClient> userManager,
    IResourceManager<KCTestHelperBase> resourceClient,
    IInfluxDBService influxService,
    ISimulatorClient<SimulatorClientInstance1> simulatorInstance1,
    ISimulatorClient<SimulatorClientInstance2> simulatorInstance2,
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
    private readonly IMqttSparkplugSubscriberMock _mqttSparkplugSubscriberMock = mqttSparkplugSubscriberMock;
    private readonly IMqttMessageReceivedProvider _mqttMessageReceivedProvider = mqttMessageReceivedProvider;
    private readonly IInfluxDBService _influxService = influxService;
    private readonly ISimulatorClient<SimulatorClientInstance1> _simulatorInstance1 = simulatorInstance1;
    private readonly ISimulatorClient<SimulatorClientInstance2> _simulatorInstance2 = simulatorInstance2;
    private readonly string _dateTimeFormat = DatetimeFormat.datetimeFormat;
    private readonly int _networkDelayToInflux = Delay.networInfluxDelay;
    private readonly string _timeseriesNamespace = "history";
    private readonly string _undefined = "N/A";

    [Fact, CleanUpInfluxDB, CleanUpDeviceMetricMapDB]
    public async Task SendMetricToInflux_ShouldBe_Ok_IfEverythingIsOk()
    {
        try
        {
            //Arrange
            await _mqttSparkplugSubscriberMock.StartAsync();

            var from = DateTime.UtcNow;
            var (metricNameToSend, metricValueToSend) = ("Humidity", 20);
            var metrics = new Dictionary<string, object> { { metricNameToSend, metricValueToSend } };
            var device = Device.SR_R1_D1;
            var deviceNamespace = Device.Namespace;
            var histParams = Setup_InfluxHistoryParams(deviceNamespace, device, from);
            var expectedMqttMessagesOrder = new Queue<MqttSparkplugMessage>();
            var mqttDDataMessage = GenerateDDataSparkplugMessage(histParams.ThingId, metrics, AssetGroup.SR_R1, DeviceIdentifier.D1);
            expectedMqttMessagesOrder.Enqueue(mqttDDataMessage);

            //Act
            IVoidOperationResult populateDeviceMetricMapDB = await DeviceMetricMapper.PopulateDeviceMetricMapAsync(histParams.ThingId, _knownDeviceMetricsDatabase);
            populateDeviceMetricMapDB.ShouldBeSuccess();

            IVoidOperationResult simulateDeviceOpResult = await _simulatorInstance1.SimulateDeviceDataAsync(device, metrics);
            simulateDeviceOpResult.ShouldBeSuccess();

            await Task.Delay(_networkDelayToInflux);

            var opResult = await _influxService.QueryHistoryDataAsync(histParams);

            var influxHistoryResult = opResult.Result;

            //Assert
            opResult.ShouldBeSuccess();
            Assert.Single(influxHistoryResult!.Metrics);
            for (int i = 0; i < influxHistoryResult.Metrics.Count; i++)
            {
                Verify_Record(influxHistoryResult, metricNameToSend, metricValueToSend, device, deviceNamespace, MessageType.DDATA);
            }

            var messagesReceived = _mqttMessageReceivedProvider.GetMessagesReceived();

            Verify_MqttMessages(expectedMqttMessagesOrder, messagesReceived);
        }
        finally
        {
            _mqttMessageReceivedProvider.ClearMessages();
            await _mqttSparkplugSubscriberMock.StopAsync();
        }
    }

    [Fact, CleanUpInfluxDB, CleanUpDeviceMetricMapDB]
    public async Task SendListOfMetricsToInflux_ShouldBe_Ok_IfEverythingIsOk()
    {
        try
        {
            //Arrange
            await _mqttSparkplugSubscriberMock.StartAsync();

            var from = DateTime.UtcNow;
            var metricValueToSend = 20;
            var device = Device.SR_R1_D1;
            var deviceNamespace = Device.Namespace;
            var metrics = new Dictionary<string, object>
            {
                { "Temperature", metricValueToSend },
                { "Humidity",    metricValueToSend },
                { "Wind Force",  metricValueToSend },
                { "Brightness",  metricValueToSend }
            };
            var histParams = Setup_InfluxHistoryParams(deviceNamespace, device, from);
            var expectedMqttMessagesOrder = new Queue<MqttSparkplugMessage>();
            var mqttDDataMessage = GenerateDDataSparkplugMessage(histParams.ThingId, metrics, AssetGroup.SR_R1, DeviceIdentifier.D1);
            expectedMqttMessagesOrder.Enqueue(mqttDDataMessage);

            //Act
            IVoidOperationResult populateDeviceMetricMapDB = await DeviceMetricMapper.PopulateDeviceMetricMapAsync(histParams.ThingId, _knownDeviceMetricsDatabase);
            populateDeviceMetricMapDB.ShouldBeSuccess();

            IVoidOperationResult simulateDeviceOpResult = await _simulatorInstance1.SimulateDeviceDataAsync(device, metrics);
            simulateDeviceOpResult.ShouldBeSuccess();

            await Task.Delay(_networkDelayToInflux);

            var opResult = await _influxService.QueryHistoryDataAsync(histParams);
            var influxHistoryResult = opResult.Result;

            //Assert
            opResult.ShouldBeSuccess();
            Assert.Equal(4, influxHistoryResult!.Metrics.Count);

            for (int i = 0; i < influxHistoryResult.Metrics.Count; i++)
            {
                var (name, value) = metrics.ElementAt(i);
                Verify_Record(influxHistoryResult, name, value, device, deviceNamespace, MessageType.DDATA);
            }

            var messagesReceived = _mqttMessageReceivedProvider.GetMessagesReceived();

            Verify_MqttMessages(expectedMqttMessagesOrder, messagesReceived);
        }
        finally
        {
            _mqttMessageReceivedProvider.ClearMessages();
            await _mqttSparkplugSubscriberMock.StopAsync();
        }
    }

    [Fact, CleanUpInfluxDB, CleanUpDeviceMetricMapDB]
    public async Task SendDDataWithSingleMetricFromDifferentDevices_WithPreviousDBirth_ShouldBe_Ok_IfEverythingIsOk()
    {
        try
        {
            //Arrange
            await _mqttSparkplugSubscriberMock.StartAsync();

            var from = DateTime.UtcNow;
            var (metricNameToSend, metricValueToSend) = ("Humidity", 20);
            var device1 = Device.SR_R1_D1;
            var device2 = Device.SR_R2_D2;
            var deviceNamespace = Device.Namespace;
            var metrics = new Dictionary<string, object> { { metricNameToSend, metricValueToSend } };
            var histParamsDevice1 = Setup_InfluxHistoryParams(deviceNamespace, device1, from);
            var histParamsDevice2 = Setup_InfluxHistoryParams(deviceNamespace, device2, from);
            var expectedMqttMessagesOrder = new Queue<MqttSparkplugMessage>();
            var device1MqttDDataMessage = GenerateDDataSparkplugMessage(histParamsDevice1.ThingId, metrics, AssetGroup.SR_R1, DeviceIdentifier.D1);
            var device2MqttDDataMessage = GenerateDDataSparkplugMessage(histParamsDevice2.ThingId, metrics, AssetGroup.SR_R2, DeviceIdentifier.D2);
            expectedMqttMessagesOrder.Enqueue(device1MqttDDataMessage);
            expectedMqttMessagesOrder.Enqueue(device2MqttDDataMessage);

            IVoidOperationResult populateDevice1MetricMapDB = await DeviceMetricMapper.PopulateDeviceMetricMapAsync(histParamsDevice1.ThingId, _knownDeviceMetricsDatabase);
            populateDevice1MetricMapDB.ShouldBeSuccess();

            IVoidOperationResult populateDevice2MetricMapDB = await DeviceMetricMapper.PopulateDeviceMetricMapAsync(histParamsDevice2.ThingId, _knownDeviceMetricsDatabase);
            populateDevice2MetricMapDB.ShouldBeSuccess();

            IVoidOperationResult simulateDevice1OpResult = await _simulatorInstance1.SimulateDeviceDataAsync(device1, metrics);
            simulateDevice1OpResult.ShouldBeSuccess();

            IVoidOperationResult simulateDevice2OpResult = await _simulatorInstance2.SimulateDeviceDataAsync(device2, metrics);
            simulateDevice2OpResult.ShouldBeSuccess();

            await Task.Delay(_networkDelayToInflux);

            var messagesReceived = _mqttMessageReceivedProvider.GetMessagesReceived();

            //Act
            var opResultDevice1 = await _influxService.QueryHistoryDataAsync(histParamsDevice1);

            //Assert
            opResultDevice1.ShouldBeSuccess();
            Assert.Single(opResultDevice1.Result!.Metrics);
            Verify_Record(opResultDevice1.Result!, metricNameToSend, metricValueToSend, device1, deviceNamespace, MessageType.DDATA);

            //Act
            var opResultDevice2 = await _influxService.QueryHistoryDataAsync(histParamsDevice2);

            //Assert
            opResultDevice2.ShouldBeSuccess();
            Assert.Single(opResultDevice2.Result!.Metrics);
            Verify_Record(opResultDevice2.Result!, metricNameToSend, metricValueToSend, device2, deviceNamespace, MessageType.DDATA);

            Verify_MqttMessages(expectedMqttMessagesOrder, messagesReceived);
        }
        finally
        {
            _mqttMessageReceivedProvider.ClearMessages();
            await _mqttSparkplugSubscriberMock.StopAsync();
        }
    }

    [Fact, CleanUpInfluxDB, CleanUpDeviceMetricMapDB]
    public async Task SendDDataFromSingleDevice_WithoutPreviousDBirth_ShouldTriggerRebirth()
    {
        try
        {
            //Arrange
            await _mqttSparkplugSubscriberMock.StartAsync();

            var (metricNameToSend, metricValueToSend) = ("Humidity", 20);
            var metrics = new Dictionary<string, object> { { metricNameToSend, metricValueToSend } };
            var (doubleValueAfterRebirth, boolValueAfterRebirth) = (0, false);
            var defaultDBirthAliasMetricMap = new Dictionary<ulong, object> { { 1, 0 }, { 2, 0 }, { 3, 0 }, { 4, 0 }, { 5, false }, { 6, false } }; //alias -> initial value sent from simulator
            var device = Device.SR_R1_D1;
            var numberOfExpectedMetrics = 8;
            var thingId = $"{Device.Namespace}:{device.Replace('-', ':')}";
            var from = DateTime.UtcNow;
            var deviceNamespace = Device.Namespace;
            var histParams = Setup_InfluxHistoryParams(deviceNamespace, device, from);
            var expectedMqttMessagesOrder = new Queue<MqttSparkplugMessage>();
            var mqttDDataMessage = GenerateDDataSparkplugMessage(thingId, metrics, AssetGroup.SR_R1, DeviceIdentifier.D1);
            var mqttDDeathMessage = GenerateDDeathSparkplugMessage(thingId, AssetGroup.SR_R1, DeviceIdentifier.D1);
            var mqttDBirthMessage = GenerateDBirthSparkplugMessage(thingId, defaultDBirthAliasMetricMap, AssetGroup.SR_R1, DeviceIdentifier.D1);

            expectedMqttMessagesOrder.Enqueue(mqttDDataMessage);
            expectedMqttMessagesOrder.Enqueue(mqttDDeathMessage);
            expectedMqttMessagesOrder.Enqueue(mqttDBirthMessage);

            //Act
            IVoidOperationResult simulateDeviceOpResult = await _simulatorInstance1.SimulateDeviceDataAsync(device, metrics);
            simulateDeviceOpResult.ShouldBeSuccess();

            await Task.Delay(_networkDelayToInflux);

            var opResult = await _influxService.QueryHistoryDataAsync(histParams);
            var influxHistoryResult = opResult.Result;

            //Assert
            var messagesReceived = _mqttMessageReceivedProvider.GetMessagesReceived();
            Verify_MqttMessages(expectedMqttMessagesOrder, messagesReceived);

            var deviceMetricsOpResult = await _knownDeviceMetricsDatabase.GetDeviceMetricsAsync(m => m.ThingId == thingId);
            deviceMetricsOpResult.ShouldBeSuccess();
            Verify_DatabaseState(deviceMetricsOpResult.Result!);

            opResult.ShouldBeSuccess();
            var actualNumberOfMetrics = influxHistoryResult!.Metrics.Count;
            Assert.Equal(numberOfExpectedMetrics, actualNumberOfMetrics);
            for (int i = 0; i < numberOfExpectedMetrics; i++)
            {
                var metric = influxHistoryResult.Metrics[i];
                var messageType = metric.MessageType;
                var metricName = metric.Name;
                var type = metric.Type;
                object valueToCompare = _undefined, nameToCompare = _undefined, typeToCompare = _undefined;

                if (messageType!.Equals(MessageType.DDATA))
                {
                    valueToCompare = type!.Equals("Double") ? doubleValueAfterRebirth : boolValueAfterRebirth;
                    nameToCompare = metricName!;
                    typeToCompare = type!;
                }

                Verify_Record(influxHistoryResult, nameToCompare.ToString()!, valueToCompare, device, deviceNamespace, messageType, typeToCompare.ToString());
            }
        }
        finally
        {
            _mqttMessageReceivedProvider.ClearMessages();
            await _mqttSparkplugSubscriberMock.StopAsync();
        }
    }

    [Fact, CleanUpInfluxDB, CleanUpDeviceMetricMapDB]
    public async Task SendDDeathFromSingleDevice_ShouldRemoveEntriesFromDB()
    {
        try
        {
            //Arrange
            await _mqttSparkplugSubscriberMock.StartAsync();

            var device = Device.SR_R1_D1;
            var thingId = $"{Device.Namespace}:{device.Replace('-', ':')}";
            var mqttDDeathMessage = GenerateDDeathSparkplugMessage(thingId, AssetGroup.SR_R1, DeviceIdentifier.D1);
            var expectedMqttMessagesOrder = new Queue<MqttSparkplugMessage>();
            expectedMqttMessagesOrder.Enqueue(mqttDDeathMessage);

            //Act
            IVoidOperationResult populateDeviceMetricMapDB = await DeviceMetricMapper.PopulateDeviceMetricMapAsync(thingId, _knownDeviceMetricsDatabase);
            populateDeviceMetricMapDB.ShouldBeSuccess();

            IVoidOperationResult simulateDeviceDeathOpResult = await _simulatorInstance1.SimulateDeviceDeathAsync(device);
            simulateDeviceDeathOpResult.ShouldBeSuccess();

            await Task.Delay(_networkDelayToInflux);

            //Assert
            var messagesReceived = _mqttMessageReceivedProvider.GetMessagesReceived();
            Verify_MqttMessages(expectedMqttMessagesOrder, messagesReceived);

            var deviceMetricsOpResult = await _knownDeviceMetricsDatabase.GetDeviceMetricsAsync(m => m.ThingId == thingId);
            deviceMetricsOpResult.ShouldBeSuccess();
            var deviceMetrics = deviceMetricsOpResult.Result!;
            Assert.Empty(deviceMetrics);
        }
        finally
        {
            _mqttMessageReceivedProvider.ClearMessages();
            await _mqttSparkplugSubscriberMock.StopAsync();
        }
    }

    [Theory, CleanUpInfluxDB, CleanUpDeviceMetricMapDB]
    [InlineData(150)]
    public async Task SendLoadsOfMetricsToInflux_ShouldStoreAll(int setsOfMetrics)
    {
        //Arrange
        var from = DateTime.UtcNow;
        var device = Device.SR_R1_D1;
        var numberOfMetricsPerSimulator = 6; // Exists 7 metrics per simulator, but Rebirth is not counted, because ingestor ignores it
        var deviceNamespace = Device.Namespace;
        var histParams = Setup_InfluxHistoryParams(deviceNamespace, device, from);

        IVoidOperationResult populateDeviceMetricMapDB = await DeviceMetricMapper.PopulateDeviceMetricMapAsync(histParams.ThingId, _knownDeviceMetricsDatabase);
        populateDeviceMetricMapDB.ShouldBeSuccess();

        for (int i = 0; i < setsOfMetrics; i++)
        {
            IVoidOperationResult simulateDeviceOpResult = await _simulatorInstance1.SimulateDeviceRandomDataAsync(device);
            await Task.Delay(Delay.simulatorDelay);

            simulateDeviceOpResult.ShouldBeSuccess();
        }

        await Task.Delay(_networkDelayToInflux);

        //Act
        var opResult = await _influxService.QueryHistoryDataAsync(histParams);

        //Assert
        opResult.ShouldBeSuccess();
        Assert.Equal(setsOfMetrics * numberOfMetricsPerSimulator, opResult.Result!.Metrics.Count);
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

    private void Verify_Record(InfluxHistoryResult record, string metricName, object metricValue, string device, string deviceNamespace, string messageType, string? type = "Double")
    {
        string[] parts = device.Split('-');
        string assetGroup = parts[0];
        string node = parts[1];
        string deviceName = parts[2];

        Assert.Equal(_timeseriesNamespace, record.Measurement);
        Assert.Equal(assetGroup, record.AssetGroup);
        Assert.Equal($"{deviceNamespace}:{assetGroup}:{node}", record.NodeId);
        Assert.Equal($"{deviceNamespace}:{assetGroup}:{node}:{deviceName}", record.ThingId);

        var historyMetric = record.Metrics.FirstOrDefault(x => x.Name == metricName && x.MessageType == messageType);

        Assert.Equal($"{messageType}", $"{historyMetric!.MessageType}");
        Assert.Equal($"{type}", $"{historyMetric.Type}");
        Assert.Equal($"{metricValue}".ToLower(), $"{historyMetric.Value}".ToLower());
        Assert.Equal(metricName, historyMetric.Name);
    }

    private void Verify_MqttMessages(Queue<MqttSparkplugMessage> expectedMessages, Queue<MqttSparkplugMessage> actualMessages)
    {
        Assert.Equal(expectedMessages.Count, actualMessages.Count);

        foreach (var expectedMessage in expectedMessages)
        {
            var actualMessage = actualMessages.Dequeue();
            Assert.Equal(expectedMessage.ThingId, actualMessage.ThingId);
            Assert.Equal(expectedMessage.AssetGroup, actualMessage.AssetGroup);
            Assert.Equal(expectedMessage.NodeId, actualMessage.NodeId);
            Assert.Equal(expectedMessage.DeviceIdentifier, actualMessage.DeviceIdentifier);
            Assert.Equal(expectedMessage.MessageType, actualMessage.MessageType);
            foreach (var expectedMetric in expectedMessage.Metrics)
            {
                var actualMetric = actualMessage.Metrics.FirstOrDefault(m => m.Alias == expectedMetric.Alias);
                Assert.NotNull(actualMetric);
                Assert.Equal(expectedMetric.DataType, actualMetric.DataType);
                Assert.Equal(expectedMetric.Value, actualMetric.Value);
            }
        }
    }

    private MqttSparkplugMessage GenerateDDataSparkplugMessage(string thingId, Dictionary<string, object> metrics, string assetGroup, string deviceIdentifier)
    {
        return new MqttSparkplugMessage
            (
                thingId,
                assetGroup,
                Node.Node1,
                deviceIdentifier,
                SparkplugMessageType.DeviceData,
                metrics.Select(
                    m =>
                    new Metric(DataType.Double, m.Value)
                    {
                        Alias = (ulong?)MetricAliasMap.SimulatorKnownMetrics.FirstOrDefault(x => x.Value == m.Key).Key
                    }
                ).ToArray()
            );
    }

    private MqttSparkplugMessage GenerateDBirthSparkplugMessage(string thingId, Dictionary<ulong, object> metrics, string assetGroup, string deviceIdentifier)
    {
        return new MqttSparkplugMessage
            (
                thingId,
                assetGroup,
                Node.Node1,
                deviceIdentifier,
                SparkplugMessageType.DeviceBirth,
                [.. metrics.Select(
                    m =>
                    {
                        Metric metric;
                        if (m.Value is bool)
                        {
                            metric = new Metric(DataType.Boolean, m.Value);
                        }
                        else
                        {
                            metric = new Metric(DataType.Double, m.Value);
                        }
                        metric.Alias = m.Key;
                        return metric;
                    }
                )]
            );
    }

    private MqttSparkplugMessage GenerateDDeathSparkplugMessage(string thingId, string assetGroup, string deviceIdentifier)
    {
        return new MqttSparkplugMessage
            (
                thingId,
                assetGroup,
                Node.Node1,
                deviceIdentifier,
                SparkplugMessageType.DeviceDeath,
                []
            );
    }

    private void Verify_DatabaseState(List<DeviceMetricMap> deviceMetrics)
    {
        foreach (var metric in deviceMetrics)
        {
            var expectedMetric = MetricAliasMap.SimulatorKnownMetrics.FirstOrDefault(x => (ulong)x.Key == metric.Alias);
            Assert.Equal(expectedMetric.Value, metric.Name);
        }
    }
}