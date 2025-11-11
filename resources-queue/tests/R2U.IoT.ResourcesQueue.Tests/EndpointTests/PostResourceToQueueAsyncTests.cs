using System.Text.Json;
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
public class PostResourceToQueueAsyncTests(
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
    [InlineData(true)]
    [InlineData(false)]
    public async Task PostResourceToQueueAsync_ShouldSuccess_IfNotInQueue(bool isDevice)
    {
        QueueItem? getQueueItem = null;

        try
        {
            // Arrange
            var priority = GetPriorityLevel(isDevice);
            Resource resource = Setup_Resource(isDevice);

            // Act
            var response = await PostResourceToQueueAsync(resource);

            // Assert
            response.ShouldBe202Accepted();
            await Task.Delay(taskDelay);

            getQueueItem = await GetQueueItemAsync(resource.Name);
            AssertEnqueueQueueItem(getQueueItem, priority, resource);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(getQueueItem);
        }
    }

    [Theory]
    [InlineData(ItemStatus.Failed)]
    [InlineData(ItemStatus.Unprocessed)]
    public async Task PostResourceToQueueAsync_ShouldSussess_IfAddNotProcessedInQueue(ItemStatus insertStatus)
    {
        QueueItem? insertedItem = null;

        try
        {
            // Arrange
            var isDevice = true;
            var priority = GetPriorityLevel(isDevice);
            Resource resource = Setup_Resource(isDevice);
            insertedItem = await InsertKeycloakQueueItemAsync(resource!, insertStatus, Actions.Upsert, priority);

            var expectedStatus = ItemStatus.Unprocessed;

            // Act
            var response = await PostResourceToQueueAsync(resource);

            // Assert
            response.ShouldBe202Accepted();
            await Task.Delay(taskDelay);

            var opGetQueueItem = await GetWhereAsync<QueueItem>(x => x.ThingId == resource.Name && x.ItemStatus == expectedStatus);
            Assert.NotNull(opGetQueueItem);
            Assert.Contains(opGetQueueItem, x => x.ThingId == resource.Name);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(insertedItem);
        }
    }

    [Theory]
    [InlineData(Actions.Upsert, ItemStatus.Unprocessed)]
    [InlineData(Actions.Upsert, ItemStatus.Failed)]
    [InlineData(Actions.Upsert, ItemStatus.Processed)]
    [InlineData(Actions.Delete, ItemStatus.Unprocessed)]
    [InlineData(Actions.Delete, ItemStatus.Failed)]
    [InlineData(Actions.Delete, ItemStatus.Processed)]
    public async Task PostResourceToQueueAsync_ShouldSuccess_IfResourceAlreadyInQueue(Actions action, ItemStatus insertStatus)
    {
        QueueItem? insertedItem = null;

        try
        {
            // Arrange
            var isDevice = true;
            var priority = GetPriorityLevel(isDevice);
            Resource resource = Setup_Resource(isDevice);
            insertedItem = await InsertKeycloakQueueItemAsync(resource!, insertStatus, action, priority);

            var expectedStatus = ItemStatus.Unprocessed;
            var expectedAction = Actions.Upsert;

            // Act
            var response = await PostResourceToQueueAsync(resource);

            // Assert
            response.ShouldBe202Accepted();
            await Task.Delay(taskDelay);

            var opGetQueueItem = await GetWhereAsync<QueueItem>(x => x.ThingId == resource.Name && x.ItemStatus == expectedStatus && x.Action == expectedAction);
            Assert.NotNull(opGetQueueItem);
            Assert.Contains(opGetQueueItem, x => x.ThingId == resource.Name);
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

    private Resource Setup_Resource(bool isDevice)
    {
        var nodeResource = SeedDevices.NodeResource();

        if (isDevice)
        {
            var deviceResource = SeedDevices.DeviceResource(nodeResource!.Name);

            return deviceResource;
        }

        return nodeResource;
    }

    private PriorityLevel GetPriorityLevel(bool isDevice)
    {
        return isDevice ? PriorityLevel.Low : PriorityLevel.High;
    }

    private void AssertEnqueueQueueItem(QueueItem actualQueueItem, PriorityLevel expectedPriority, Resource expectedResource, Actions expectedAction = Actions.Upsert)
    {
        Assert.Equal(expectedAction, actualQueueItem.Action);
        Assert.Equal(ItemStatus.Unprocessed, actualQueueItem.ItemStatus);
        Assert.Equal(expectedResource.Name, actualQueueItem.ThingId);
        Assert.Equal(expectedPriority, actualQueueItem.Priority);
        AssertEqualResource(expectedResource, JsonSerializer.Deserialize<Resource>(actualQueueItem.JsonData)!);
    }

    private void AssertEqualResource(Resource expected, Resource actual)
    {
        Assert.Equal(expected.Id, actual.Id);
        Assert.Equal(expected.Name, actual.Name);
        Assert.Equal(expected.DisplayName, actual.DisplayName);
        Assert.Equal(expected.Type, actual.Type);
        Assert.Equivalent(expected.Uris, actual.Uris);
        Assert.Equivalent(expected.Scopes, actual.Scopes);
        Assert.Equal(expected.ParentName, actual.ParentName);
    }
}