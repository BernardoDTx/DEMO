using System.Text.Json;
using DAE.Authentication.Client.Resource;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DAE.IoT.Simulator.Client.Entities.SimulatorEntity;
using DTx.Base.Common.Misc;
using DTx.Base.Domain.Common;
using R2U.IoT.ResourcesQueue.Constants;
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2U.IoT.ResourcesQueue.Entities.Data.Enums;
using R2U.IoT.ResourcesQueue.Jobs.ProcessInconsistentItemsJob.Interfaces;
using R2U.IoT.ResourcesQueue.Tests.Configs;
using R2U.IoT.ResourcesQueue.Tests.Constants;
using R2U.IoT.ResourcesQueue.Tests.Entities;
using R2U.IoT.ResourcesQueue.Tests.Entities.Constants;
using R2U.IoT.ResourcesQueue.Tests.Entities.Resources;

namespace R2U.IoT.ResourcesQueue.Tests.JobTests;

[CollectionDefinition(WebApiCollection.CollectionName, DisableParallelization = true)]
[Collection(WebApiCollection.CollectionName)]
public class ProcessInconsistentItemsTests(
    IUnitOfWork unitofWork,
    IResourceManager<KCTestHelperBase> resourceClient,
    IHttpClientFactory httpClientFactory,
    IProcessInconsistentItemsJob processInconsistentItemsJob,
    IDittoClient<DittoSuperAdminClient> dittoClient,
    ISimulatorClient<SimulatorAdminClient> simulatorClient)
    : ApiCall(
        unitofWork,
        resourceClient,
        httpClientFactory)
{
    private readonly IProcessInconsistentItemsJob _processInconsistentItemsJob = processInconsistentItemsJob;
    private readonly IDittoClient<DittoSuperAdminClient> _dittoClient = dittoClient;
    private readonly ISimulatorClient<SimulatorAdminClient> _simulatorClient = simulatorClient;

    private readonly string _testType = TestType.ProcessInconsistentItems;
    private readonly string _permission = Permission.Microservice;

    public async Task ProcessInconsistentItems_ShouldSuccess_IfDeviceExistsOnDitto()
    {
        var dittoDevice = Device.DittoDevice;

        try
        {
            // Arrange
            var simulatorDevice = Device.SimulatorDevice;
            await Setup_InconsistentDevice_Async(simulatorDevice, dittoDevice);

            // Act
            await _processInconsistentItemsJob.ProcessAsync();

            // Assert
            await Task.Delay(Delay.inconsistencyBirthDelay);
            var dittoOpResult = await _dittoClient.GetThingByIdAsync(dittoDevice);
            Assert.True(dittoOpResult.IsSuccess);
            AssertDittoDeviceConsistency(dittoOpResult.Result!);

            var queueItem = await GetWhereAsync<QueueItem>(x => x.ThingId == dittoDevice && x.Action == Actions.DeviceInconsistency);
            Assert.Empty(queueItem);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(dittoDevice);
        }
    }

    [Theory]
    [InlineData(ItemStatus.Processed)]
    [InlineData(ItemStatus.Unprocessed)]
    public async Task ProcessInconsistentItems_ShouldFail_IfDeviceDontExistsOnDitto(ItemStatus itemStatus)
    {
        var thingId = string.Empty;
        bool insertedOnDitto = false;

        try
        {
            // Arrange
            var messageType = ConsistencyActions.REBIRTH;
            thingId = SeedDevices.GenerateDeviceName(_permission, messageType.ToDescription(), _testType);
            (var insertedItem, _) = await Setup_QueueItems_Async(thingId, itemStatus);

            // Act
            await _processInconsistentItemsJob.ProcessAsync();

            // Assert
            var getQueueItem = await GetWhereAsync<QueueItem>(x => x.ThingId == thingId);

            Assert.Empty(getQueueItem);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(thingId, insertedOnDitto);
        }
    }

    [Fact]
    public async Task ProcessInconsistentItems_ShouldSuccess_IfNoUnprocessedItems()
    {
        var thingId = string.Empty;
        bool insertedOnDitto = false;

        try
        {
            // Arrange
            var messageType = ConsistencyActions.REBIRTH;
            var itemStatus = ItemStatus.Processed;
            var insertKeycloakQueueItem = true;
            thingId = SeedDevices.GenerateDeviceName(_permission, messageType.ToDescription(), _testType);
            (var consistencyItem, var keyloackItem) = await Setup_QueueItems_Async(thingId, itemStatus, insertKeycloakQueueItem, int.MaxValue);

            // Act
            await _processInconsistentItemsJob.ProcessAsync();

            // Assert
            var queueItem = await GetQueueItemAsync(consistencyItem.Id);
            AssertInconsistencyQueueItem(queueItem, thingId, itemStatus);

            queueItem = await GetQueueItemAsync(keyloackItem!.Id);
            Assert.Equal(thingId, queueItem.ThingId);
            Assert.Equal(Actions.Upsert, queueItem.Action);
            Assert.Equal(ItemStatus.Unprocessed, queueItem.ItemStatus);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(thingId, insertedOnDitto);
        }
    }

    private async Task<QueueItem> Setup_InconsistentDevice_Async(string simulatorDevice, string dittoDevice)
    {
        await _dittoClient.DeleteThingByIdAsync(dittoDevice);
        await CleanQueueAsync();

        var simulateOpResult = await _simulatorClient.SimulateDeviceRandomDataAsync(simulatorDevice);
        Assert.True(simulateOpResult.IsSuccess);
        await Task.Delay(Delay.simulatorDelay);

        var dittoOpResult = await _dittoClient.GetThingByIdAsync(dittoDevice);
        Assert.True(dittoOpResult.IsSuccess);
        AssertDittoDeviceConsistency(dittoOpResult.Result!, false);
        await Task.Delay(Delay.dittoConnectionDelay);

        var queueItem = default(QueueItem);
        try
        {
            queueItem = await GetQueueItemAsync(dittoDevice, Actions.DeviceInconsistency);
        }
        catch (Exception)
        {
            if (queueItem == null)
            {
                queueItem = await InsertInconsistentQueueItemAsync(dittoDevice, ItemStatus.Unprocessed);
            }
        }

        Assert.NotNull(queueItem);
        AssertInconsistencyQueueItem(queueItem);

        return queueItem;
    }

    private async Task<(QueueItem consistencyItem, QueueItem? keycloackItem)> Setup_QueueItems_Async(string thingId, ItemStatus itemStatus, bool insertKeycloakQueueItem = false, int retries = 0)
    {
        await CleanQueueAsync();

        var consistencyItem = await InsertInconsistentQueueItemAsync(thingId, itemStatus, retries: retries);

        if (insertKeycloakQueueItem)
        {
            var keycloackItem = await InsertKeycloakQueueItemAsync(thingId, ItemStatus.Unprocessed, Actions.Upsert);

            return (consistencyItem, keycloackItem);
        }

        return (consistencyItem, null);
    }

    private async Task Handle_Rollback_Async(string dittoDevice, bool insertedOnDitto = true)
    {
        if (string.IsNullOrEmpty(dittoDevice))
        {
            return;
        }

        if (insertedOnDitto)
        {
            var deleteOpResult = await _dittoClient.DeleteThingByIdAsync(dittoDevice);
        }

        var queueItemList = await GetWhereAsync<QueueItem>(x => x.ThingId == dittoDevice);

        if (queueItemList.Count > 0)
        {
            var ids = queueItemList.Select(x => x.Id).ToArray();
            await RollbackDatabaseAsync<QueueItem>(ids);
        }
    }

    private void AssertDittoDeviceConsistency(DittoDevice device, bool isConsistent = true)
    {
        // TODO: change when update to new package version
        FeatureMetric? metrics = device.Features.Metrics;
        Dictionary<string, DittoFeatureProperty>? properties = metrics!.Properties;
        DittoFeatureProperty connectionStatusProperty = properties!.GetValueOrDefault("connectionStatus")!;
        object connectionStatusValue = connectionStatusProperty.Value!;

        ConnectionStatus? connectionStatus = JsonSerializer.Deserialize<ConnectionStatus>(connectionStatusValue.ToString()!);

        Assert.NotNull(connectionStatus);

        var deviceConsistency = connectionStatus.lastBirthAt != null &&
                                  connectionStatus.lastMetricAt != null &&
                                  connectionStatus.lastMetricAt.timestamp >= connectionStatus.lastBirthAt.timestamp &&
                                  (connectionStatus.lastDeathAt == null || connectionStatus.lastDeathAt.timestamp > connectionStatus.lastMetricAt.timestamp);


        Assert.Equal(isConsistent, deviceConsistency);
    }

    private void AssertInconsistencyQueueItem(QueueItem queueItem, string thingId = Device.DittoDevice, ItemStatus expectedStatus = ItemStatus.Unprocessed)
    {
        Assert.Equal(thingId, queueItem.ThingId);
        Assert.Equal(Actions.DeviceInconsistency, queueItem.Action);
        Assert.Equal(expectedStatus, queueItem.ItemStatus);
    }
}