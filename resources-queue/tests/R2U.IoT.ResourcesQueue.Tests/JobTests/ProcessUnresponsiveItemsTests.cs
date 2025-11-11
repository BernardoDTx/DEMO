using DAE.Authentication.Client.Resource;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DTx.Base.Domain.Common;
using R2U.IoT.ResourcesQueue.Constants;
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2U.IoT.ResourcesQueue.Entities.Data.Enums;
using R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob.Interfaces;
using R2U.IoT.ResourcesQueue.Tests.Entities;
using R2U.IoT.ResourcesQueue.Tests.Entities.Constants;
using R2U.IoT.ResourcesQueue.Tests.Entities.Resources;

namespace R2U.IoT.ResourcesQueue.Tests.JobTests;

[CollectionDefinition(WebApiCollection.CollectionName, DisableParallelization = true)]
[Collection(WebApiCollection.CollectionName)]
public class ProcessUnresponsiveItemsJobTests
(
    IUnitOfWork unitofWork,
    IResourceManager<KCTestHelperBase> resourceClient,
    IHttpClientFactory httpClientFactory,
    IProcessUnresponsiveItemsJob processUnresponsiveItemsJob,
    IDittoClient<DittoSuperAdminClient> dittoClient
)
    : ApiCall(
        unitofWork,
        resourceClient,
        httpClientFactory)
{
    private readonly IProcessUnresponsiveItemsJob _processUnresponsiveItemsJob = processUnresponsiveItemsJob;
    private readonly IDittoClient<DittoSuperAdminClient> _dittoClient = dittoClient;

    [Fact]
    public async Task ProcessUnresponsiveItems_ShouldSuccess_IfDeviceExistsOnDitto()
    {
        var dittoDevice = Device.DittoDevice;

        try
        {
            // Arrange
            await Setup_DittoDevice_Async(dittoDevice);

            // Act
            await _processUnresponsiveItemsJob.ProcessAsync();

            // Assert
            await Task.Delay(Delay.inconsistencyBirthDelay);

            var dittoOpResult = await _dittoClient.GetThingByIdAsync(dittoDevice);
            Assert.True(dittoOpResult.IsSuccess);

            var queueItem = await GetQueueItemAsync(dittoDevice);
            Assert.NotNull(queueItem);

            Assert.NotNull(queueItem);
            Assert.Equal(ItemStatus.Unprocessed, queueItem.ItemStatus);
            Assert.Equal(Actions.DeviceUnresponsive, queueItem.Action);
            Assert.Equal(0, queueItem.Retries);
            Assert.Equal(PriorityLevel.Low, queueItem.Priority);
        }
        finally
        {
            await Handle_Rollback_Async(dittoDevice);
        }
    }

    [Fact]
    public async Task ProcessUnresponsiveItems_ShouldFail_WhenMaxRetriesExceeded()
    {
        var dittoDevice = Device.DittoDevice;
        bool insertedOnDitto = false;
        QueueItem? insertedQueueItem = null;

        try
        {
            // Arrange
            await Setup_DittoDevice_Async(dittoDevice, false);
            insertedOnDitto = true;

            await InsertUnresponsiveQueueItemAsync(dittoDevice);

            // Act
            await _processUnresponsiveItemsJob.ProcessAsync();

            // Assert
            await Task.Delay(Delay.inconsistencyBirthDelay);

            var queueItem = await GetQueueItemAsync(dittoDevice);
            Assert.NotNull(queueItem);
            Assert.Equal(ItemStatus.Failed, queueItem.ItemStatus);
            Assert.Equal(Actions.DeviceUnresponsive, queueItem.Action);
            Assert.Equal(1, queueItem.Retries);
            Assert.Equal(PriorityLevel.Low, queueItem.Priority);

            var dittoOpResult = await _dittoClient.GetThingByIdAsync(dittoDevice);
            Assert.True(dittoOpResult.IsSuccess);
            Assert.NotNull(dittoOpResult.Result);
            Assert.Equal(dittoDevice, dittoOpResult.Result.ThingId);
        }
        finally
        {
            await Handle_Rollback_Async(dittoDevice, insertedOnDitto);
            await Handle_QueueItemsRollback_Async(insertedQueueItem);
        }
    }

    [Fact]
    public async Task ProcessUnresponsiveItems_ShouldNotReprocess_FailedItems()
    {
        var dittoDevice = Device.DittoDevice;
        bool insertedOnDitto = false;
        QueueItem? insertedQueueItem = null;
    
        try
        {
            // Arrange
            await Setup_DittoDevice_Async(dittoDevice, false);
            insertedOnDitto = true;

            await InsertUnresponsiveQueueItemAsync(dittoDevice, ItemStatus.Failed);

            // Act
            await _processUnresponsiveItemsJob.ProcessAsync();
    
            // Assert
            await Task.Delay(Delay.inconsistencyBirthDelay);
    
            var unchangedQueueItem = await GetQueueItemAsync(dittoDevice);
            Assert.NotNull(unchangedQueueItem);
            
            Assert.Equal(ItemStatus.Failed, unchangedQueueItem.ItemStatus);
            Assert.Equal(Actions.DeviceUnresponsive, unchangedQueueItem.Action);
            Assert.Equal(1, unchangedQueueItem.Retries); //hard coded for now
            Assert.Equal(PriorityLevel.Low, unchangedQueueItem.Priority);
        }
        finally
        {
            await Handle_Rollback_Async(dittoDevice, insertedOnDitto);
            await Handle_QueueItemsRollback_Async(insertedQueueItem);
        }
    }

    private async Task CleanQueueAsync()
    {
        var allQueueItems = await GetWhereAsync<QueueItem>(x => true);
        if (allQueueItems.Count > 0)
        {
            var ids = allQueueItems.Select(x => x.Id).ToArray();
            await RollbackDatabaseAsync<QueueItem>(ids);
        }
    }

    private async Task<QueueItem?> GetQueueItemAsync(string thingId)
    {
        var queueItems = await GetWhereAsync<QueueItem>(x =>
            x.ThingId == thingId && x.Action == Actions.DeviceUnresponsive);

        return queueItems.OrderByDescending(x => x.UpdatedAt).FirstOrDefault();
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
    
    private async Task Handle_QueueItemsRollback_Async(QueueItem? queueItem, QueueItem? parentQueueItem = null, string[]? keycloakIds = null)
    {
        if (queueItem != null)
        {
            await RollbackDatabaseAsync<QueueItem>(queueItem.Id);
        }

        if (parentQueueItem != null)
        {
            await RollbackDatabaseAsync<QueueItem>(parentQueueItem.Id);
        }

        if (keycloakIds != null && keycloakIds.Count() > 0)
        {
            await RollbackResourcesKeycloakAsync(keycloakIds);
        }
    }

    private async Task InsertUnresponsiveQueueItemAsync(string thingId, ItemStatus itemStatus = ItemStatus.Processed)
    {
        var maxRetries = 0;

        await InsertUnresponsiveQueueItemAsync(thingId, itemStatus, retries: maxRetries + 1);
    }

    private async Task Setup_DittoDevice_Async(string dittoDevice, bool makeUnresponsive = true)
    {
        await _dittoClient.DeleteThingByIdAsync(dittoDevice);
        await CleanQueueAsync();

        var unresponsiveDevice = SeedDevices.DittoDeviceSeed(
            thingId: dittoDevice,
            makeUnresponsive: makeUnresponsive,
            isHealthy: true
        );

        var createOpResult = await _dittoClient.PutThingAsync(unresponsiveDevice);
        Assert.True(createOpResult.IsSuccess);

        await Task.Delay(Delay.dittoConnectionDelay);

        var dittoOpResult = await _dittoClient.GetThingByIdAsync(dittoDevice);
        Assert.True(dittoOpResult.IsSuccess);
    }
}