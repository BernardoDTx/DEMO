using DAE.Authentication.Client.Resource;
using DAE.Authentication.Common.Entities;
using DTx.Base.Common.Misc;
using DTx.Base.Domain.Common;
using R2U.IoT.ResourcesQueue.Endpoints.ConsistencyResourceEndpoints;
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2U.IoT.ResourcesQueue.Entities.Data.Enums;
using R2U.IoT.ResourcesQueue.Tests.Constants;
using R2U.IoT.ResourcesQueue.Tests.Entities;
using R2U.IoT.ResourcesQueue.Tests.Entities.Constants;
using R2U.IoT.ResourcesQueue.Tests.Entities.Resources;

namespace R2U.IoT.ResourcesQueue.Tests.EndpointTests;

[CollectionDefinition(WebApiCollection.CollectionName, DisableParallelization = true)]
[Collection(WebApiCollection.CollectionName)]
public class PostInconsistentResourceToQueueAsyncTests(
    IUnitOfWork unitofWork,
    IResourceManager<KCTestHelperBase> resourceClient,
    IHttpClientFactory httpClientFactory)
    : ApiCall(
        unitofWork,
        resourceClient,
        httpClientFactory)
{
    private const int taskDelay = 1000;
    private readonly string _testType = TestType.PostInconsistencyResource;
    private readonly string _permission = Permission.Microservice;

    [Fact]
    public async Task PostInconsistentResourceToQueueAsync_ShouldSuccess_IfRebirthActionNotInQueue()
    {
        QueueItem? getQueueItem = null;

        try
        {
            // Arrange
            var action = ConsistencyActions.REBIRTH;
            var thingId = SeedDevices.GenerateDeviceName(_permission, action.ToDescription(), _testType);
            DeviceConsistencyRequestBody deviceConsistencyRequestBody = Setup_DeviceConsistencyRequestBody(action);

            // Act
            var response = await PostInconsistentResourceToQueueAsync(thingId, deviceConsistencyRequestBody);

            // Assert
            response.ShouldBe202Accepted();
            await Task.Delay(taskDelay);

            getQueueItem = await GetQueueItemAsync(thingId);
            AssertEnqueueQueueItem(getQueueItem);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(getQueueItem);
        }
    }

    [Theory]
    [InlineData(Actions.Upsert)]
    [InlineData(Actions.Delete)]
    public async Task PostInconsistentResourceToQueueAsync_ShouldSuccess_IfKeycloakActionInQueue(Actions insertedAction)
    {
        QueueItem? getQueueItem = null;
        QueueItem? insertedItem = null;

        try
        {
            // Arrange
            var action = ConsistencyActions.REBIRTH;
            var expectedAction = Actions.DeviceInconsistency;
            DeviceConsistencyRequestBody deviceConsistencyRequestBody = Setup_DeviceConsistencyRequestBody(action);
            insertedItem = await SetupKeycloakQueueItemAsync(ItemStatus.Unprocessed, insertedAction);

            // Act
            var response = await PostInconsistentResourceToQueueAsync(insertedItem.ThingId, deviceConsistencyRequestBody);

            // Assert
            response.ShouldBe202Accepted();
            await Task.Delay(taskDelay);

            getQueueItem = await GetQueueItemAsync(insertedItem.ThingId, expectedAction);
            AssertEnqueueQueueItem(getQueueItem);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(getQueueItem);
            await Handle_Rollback_Async(insertedItem);
        }
    }

    [Theory]
    [InlineData(ItemStatus.Processed, ConsistencyActions.REBIRTH)]
    public async Task PostInconsistentResourceToQueueAsync_ShouldSuccessToEnqueue_AndSuccess_AndUpdate_IfInconsistentActionProccessedInQueue(ItemStatus itemStatus, ConsistencyActions action)
    {
        QueueItem? insertedItem = null;

        try
        {
            // Arrange
            var expectedStatus = ItemStatus.Unprocessed;
            var thingId = SeedDevices.GenerateDeviceName(_permission, action.ToDescription(), _testType);
            insertedItem = await InsertInconsistentQueueItemAsync(thingId, itemStatus);
            DeviceConsistencyRequestBody deviceConsistencyRequestBody = Setup_DeviceConsistencyRequestBody(action);

            // Act
            var response = await PostInconsistentResourceToQueueAsync(thingId, deviceConsistencyRequestBody);

            // Assert
            response.ShouldBe202Accepted();
            await Task.Delay(taskDelay);

            var queueItemList = await GetWhereAsync<QueueItem>(x => x.ThingId == thingId && x.ItemStatus == expectedStatus);
            Assert.NotEmpty(queueItemList);
            AssertEnqueueQueueItem(queueItemList.FirstOrDefault()!);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(insertedItem);
        }
    }

    [Theory]
    [InlineData(ItemStatus.Failed, ConsistencyActions.REBIRTH)]
    public async Task PostInconsistentResourceToQueueAsync_ShouldSuccessToEnqueue_AndFail_IfInconsistentActionNotProccessedInQueue(ItemStatus itemStatus, ConsistencyActions action)
    {
        QueueItem? insertedItem = null;

        try
        {
            // Arrange
            var expectedStatus = ItemStatus.Unprocessed;
            var thingId = SeedDevices.GenerateDeviceName(_permission, action.ToDescription(), _testType);
            insertedItem = await InsertInconsistentQueueItemAsync(thingId, itemStatus);
            DeviceConsistencyRequestBody deviceConsistencyRequestBody = Setup_DeviceConsistencyRequestBody(action);

            // Act
            var response = await PostInconsistentResourceToQueueAsync(thingId, deviceConsistencyRequestBody);

            // Assert
            response.ShouldBe202Accepted();
            await Task.Delay(taskDelay);

            var queueItemList = await GetWhereAsync<QueueItem>(x => x.ThingId == thingId && x.ItemStatus == expectedStatus);
            Assert.Empty(queueItemList);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(insertedItem);
        }
    }

    [Theory]
    [InlineData(ItemStatus.Failed)]
    [InlineData(ItemStatus.Unprocessed)]
    [InlineData(ItemStatus.Processed)]
    public async Task PostInconsistentResourceToQueueAsync_ShouldSuccess_If_BirthAction_And_DeleteFromQueue(ItemStatus itemStatus)
    {
        QueueItem? insertedItem = null;
        List<QueueItem>? opGetQueueItem = new List<QueueItem>();

        try
        {
            // Arrange
            var messageType = ConsistencyActions.BIRTH;
            var thingId = SeedDevices.GenerateDeviceName(_permission, messageType.ToDescription(),_testType);
            insertedItem = await InsertInconsistentQueueItemAsync(thingId, itemStatus);
            DeviceConsistencyRequestBody deviceConsistencyRequestBody = Setup_DeviceConsistencyRequestBody(messageType);

            // Act
            var response = await PostInconsistentResourceToQueueAsync(thingId, deviceConsistencyRequestBody);

            // Assert
            response.ShouldBe202Accepted();
            await Task.Delay(taskDelay);

            opGetQueueItem = await GetWhereAsync<QueueItem>(x => x.ThingId == thingId && x.Action == Actions.DeviceInconsistency);
            Assert.Empty(opGetQueueItem);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(opGetQueueItem.FirstOrDefault());
        }
    }

    [Fact]
    public async Task PostInconsistentResourceToQueueAsync_ShouldSuccessToEnqueue_AndFailToDelete_If_BirthAction_AndNoItemInQueue()
    {
        QueueItem? insertedItem = null;

        try
        {
            // Arrange
            var messageType = ConsistencyActions.BIRTH;
            var expectedAction = Actions.DeviceInconsistency;
            var thingId = SeedDevices.GenerateDeviceName(_permission, messageType.ToDescription(),_testType);
            DeviceConsistencyRequestBody deviceConsistencyRequestBody = Setup_DeviceConsistencyRequestBody(messageType);

            // Act
            var response = await PostInconsistentResourceToQueueAsync(thingId, deviceConsistencyRequestBody);

            // Assert
            response.ShouldBe202Accepted();
            await Task.Delay(taskDelay);

            var opGetQueueItem = await GetWhereAsync<QueueItem>(x => x.ThingId == thingId && x.Action == expectedAction);
            Assert.Empty(opGetQueueItem);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(insertedItem);
        }
    }

    [Theory]
    [InlineData(ItemStatus.Failed)]
    [InlineData(ItemStatus.Unprocessed)]
    [InlineData(ItemStatus.Processed)]
    public async Task PostInconsistentResourceToQueueAsync_ShouldSuccessToEnqueue_AndFailToDelete_If_BirthAction_AndNoInconsistentItemInQueue(ItemStatus insertedStatus)
    {
        QueueItem? insertedItem = null;
        List<QueueItem>? opGetQueueItem = new List<QueueItem>();

        try
        {
            // Arrange
            var messageType = ConsistencyActions.BIRTH;
            var expectedAction = Actions.Upsert;
            insertedItem = await SetupKeycloakQueueItemAsync(insertedStatus, expectedAction);
            DeviceConsistencyRequestBody deviceConsistencyRequestBody = Setup_DeviceConsistencyRequestBody(messageType);

            // Act
            var response = await PostInconsistentResourceToQueueAsync(insertedItem.ThingId, deviceConsistencyRequestBody);

            // Assert
            response.ShouldBe202Accepted();
            await Task.Delay(taskDelay);

            opGetQueueItem = await GetWhereAsync<QueueItem>(x => x.ThingId == insertedItem.ThingId && x.Action == expectedAction);
            Assert.NotNull(opGetQueueItem);
            Assert.Contains(opGetQueueItem, x => x.ThingId == insertedItem.ThingId);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(opGetQueueItem.FirstOrDefault());
        }
    }

    private async Task Handle_Rollback_Async(QueueItem? queueItem)
    {
        if (queueItem != null)
        {
            await RollbackDatabaseAsync<QueueItem>(queueItem.Id);
        }
    }

    private static DeviceConsistencyRequestBody Setup_DeviceConsistencyRequestBody(ConsistencyActions action, bool insertQueueItem = false)
    {
        var jsonData = action == ConsistencyActions.REBIRTH
            ? new Metric("Device Control/Rebirth", true)
            : null;

        return new DeviceConsistencyRequestBody(
            action, 
            jsonData
        );
    }

    private async Task<QueueItem> SetupKeycloakQueueItemAsync(
        ItemStatus insertedStatus,
        Actions expectedAction)
    {
        Resource resource = SeedDevices.NodeResource();
        return await InsertKeycloakQueueItemAsync(resource!, insertedStatus, expectedAction);
    }

    private static void AssertEnqueueQueueItem(QueueItem actualQueueItem, PriorityLevel expectedPriority = PriorityLevel.Low, Actions expectedAction = Actions.DeviceInconsistency)
    {
        Assert.Equal(expectedAction, actualQueueItem.Action);
        Assert.Equal(ItemStatus.Unprocessed, actualQueueItem.ItemStatus);
        Assert.Equal(expectedPriority, actualQueueItem.Priority);
    }
}