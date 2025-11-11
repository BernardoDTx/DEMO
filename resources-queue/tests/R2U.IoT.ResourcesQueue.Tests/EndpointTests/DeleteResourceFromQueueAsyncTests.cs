using DAE.Authentication.Client.Resource;
using DAE.Authentication.Common.Entities;
using DTx.Base.Domain.Common;
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2U.IoT.ResourcesQueue.Entities.Data.Enums;
using R2U.IoT.ResourcesQueue.Tests.Entities;
using R2U.IoT.ResourcesQueue.Tests.Entities.Constants;
using R2U.IoT.ResourcesQueue.Tests.Entities.Resources;

namespace R2U.IoT.ResourcesQueue.Tests.EndpointTests;

[CollectionDefinition(WebApiCollection.CollectionName, DisableParallelization = true)]
[Collection(WebApiCollection.CollectionName)]
public class DeleteResourceFromQueueAsyncTests(
    IUnitOfWork unitofWork,
    IResourceManager<KCTestHelperBase> resourceClient,
    IHttpClientFactory httpClientFactory)
    : ApiCall(
        unitofWork,
        resourceClient,
        httpClientFactory)
{
    private const int taskDelay = 1000;

    [Theory]
    [InlineData(ItemStatus.Failed)]
    [InlineData(ItemStatus.Processed)]
    public async Task DeleteResourceFromQueueAsync_ShouldFail_IfDeleteAlreadyInQueue(ItemStatus itemStatus)
    { 
        QueueItem? insertedItem = null;

        try
        {
            // Arrange
            var action = Actions.Delete;
            var expectedStatus = ItemStatus.Unprocessed;
            Resource resource = SeedDevices.NodeResource();
            insertedItem = await InsertKeycloakQueueItemAsync(resource!, itemStatus, action);

            // Act
            var response = await DeleteResourceFromQueueAsync(resource.Name);

            // Assert
            response.ShouldBe202Accepted();
            await Task.Delay(taskDelay);

            var opGetQueueItem = await GetWhereAsync<QueueItem>(x => x.ThingId == resource.Name && x.Action == action && x.ItemStatus == expectedStatus);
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
    [InlineData(ItemStatus.Processed)]
    public async Task DeleteResourceFromQueueAsync_ShouldSuccess_AndDeleteInconsistencyItem(ItemStatus itemStatus)
    { 
        QueueItem? inconsistentItem = null, deleteItem = null;
        List<QueueItem>? opGetInconsistentQueueItem = null;

        try
        {
            // Arrange
            var expectedAction = Actions.DeviceInconsistency;
            Resource resource = SeedDevices.NodeResource();
            inconsistentItem = await InsertInconsistentQueueItemAsync(resource.Name, itemStatus);

            // Act
            var response = await DeleteResourceFromQueueAsync(resource.Name);

            // Assert
            response.ShouldBe202Accepted();
            await Task.Delay(taskDelay);

            opGetInconsistentQueueItem = await GetWhereAsync<QueueItem>(x => x.ThingId == resource.Name && x.Action == expectedAction);
            Assert.Empty(opGetInconsistentQueueItem);

            deleteItem = await GetQueueItemAsync(resource.Name);
            AssertDeletedNotProcessedQueueItem(deleteItem, resource);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(deleteItem);

            if (opGetInconsistentQueueItem is not null && opGetInconsistentQueueItem.Count > 0)
            {
                await Handle_Rollback_Async(inconsistentItem);
            }
        }   
    }

    [Fact]
    public async Task DeleteResourceFromQueueAsync_ShouldSuccess_IfNotInQueue()
    { 
        QueueItem? getQueueItem = null;

        try
        {
            // Arrange
            Resource resource = SeedDevices.NodeResource();

            // Act
            var response = await DeleteResourceFromQueueAsync(resource.Name);

            // Assert
            response.ShouldBe202Accepted();
            await Task.Delay(taskDelay);

            var actualQueueItem = await GetQueueItemAsync(resource.Name);
            AssertDeletedNotProcessedQueueItem(actualQueueItem, resource);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(getQueueItem);
        }   
    }

    [Theory]
    [InlineData(Actions.Upsert, ItemStatus.Processed)]
    [InlineData(Actions.Upsert, ItemStatus.Failed)]
    [InlineData(Actions.Upsert, ItemStatus.Unprocessed)]
    public async Task DeleteResourceFromQueueAsync_ShouldSuccess_AndUpdateUpsertQueueItemToDelete_IfUpsertAlreadyInQueue(Actions action, ItemStatus itemStatus)
    { 
        QueueItem? insertedItem = null;

        try
        {
            // Arrange
            var resource = SeedDevices.NodeResource();
            insertedItem = await InsertKeycloakQueueItemAsync(resource!, itemStatus, action);

            // Act
            var response = await DeleteResourceFromQueueAsync(resource.Name);

            // Assert
            response.ShouldBe202Accepted();
            await Task.Delay(taskDelay);

            var actualQueueItem = await GetQueueItemAsync(resource.Name);
            AssertDeletedNotProcessedQueueItem(actualQueueItem, resource);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(insertedItem);  
        }   
    }

    private async Task Handle_Rollback_Async(QueueItem? queueItem)
    {
        if (queueItem != null)
        {
            await RollbackDatabaseAsync<QueueItem>(queueItem.Id);
        }
    }

    private void AssertDeletedNotProcessedQueueItem(QueueItem actualQueueItem, Resource deleteResource)
    {
        Assert.Equal(Actions.Delete, actualQueueItem.Action);
        Assert.Equal(ItemStatus.Unprocessed, actualQueueItem.ItemStatus);
        Assert.Equal(deleteResource.Name, actualQueueItem.ThingId);
        Assert.Equal(PriorityLevel.Low, actualQueueItem.Priority);
        Assert.Equal("{}", actualQueueItem.JsonData);
    }
}