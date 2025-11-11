using DAE.Authentication.Client.Resource;
using DAE.Authentication.Common.Entities;
using DTx.Base.Domain.Common;
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2U.IoT.ResourcesQueue.Entities.Data.Enums;
using R2U.IoT.ResourcesQueue.Entities.Exceptions;
using R2U.IoT.ResourcesQueue.Jobs.ProcessQueueItemsJob.Interfaces;
using R2U.IoT.ResourcesQueue.Tests.Entities;
using R2U.IoT.ResourcesQueue.Tests.Entities.Constants;
using R2U.IoT.ResourcesQueue.Tests.Entities.Resources;

namespace R2U.IoT.ResourcesQueue.Tests.JobTests;

[CollectionDefinition(WebApiCollection.CollectionName, DisableParallelization = true)]
[Collection(WebApiCollection.CollectionName)]
public class ProcessQueueItemsTests(
    IUnitOfWork unitofWork,
    IResourceManager<KCTestHelperBase> resourceClient,
    IHttpClientFactory httpClientFactory,
    IProcessQueueItemsJob processQueueItemsJob)
    : ApiCall(
        unitofWork,
        resourceClient,
        httpClientFactory)
{
    private readonly IProcessQueueItemsJob _processQueueItemsJob = processQueueItemsJob;

    [Theory]
    [InlineData(ItemStatus.Failed, Actions.Upsert)]
    [InlineData(ItemStatus.Unprocessed, Actions.Upsert)]
    public async Task ProcessQueueItem_ShouldSuccess_IfNodeUpsertActionNotProcessed(ItemStatus insertedItemStatus, Actions action)
    { 
        QueueItem? insertedQueueItem = null;
        List<string> keycloakIds = new List<string>();

        try
        {
            // Arrange
            var isDevice = false;
            var persistParentInKeycloak = action == Actions.Upsert;   
            (Resource resource, insertedQueueItem, _, string parentKeycloakId) = await Setup_QueueItem_Async(isDevice, insertedItemStatus, action, persistParentInKeycloak);
            keycloakIds.Add(resource.Id);

            var expectedStatus = ItemStatus.Processed;

            // Act
            await _processQueueItemsJob.ProcessAsync();

            // Assert
            await AssertUpsertItemProcessedFromQueueAsync(resource, action, expectedStatus, parentKeycloakId);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(insertedQueueItem, null, keycloakIds.ToArray());  
        }   
    }

    [Fact]
    public async Task ProcessQueueItems_ShouldThrowQueueItemsProcessFailedException_IfNodeParentNotExistInKeycloak()
    { 
        QueueItem? insertedQueueItem = null;
        QueueItem? parentQueueItem = null;

        try
        {
            // Arrange
            var isDevice = true;
            var action = Actions.Upsert;
            var persistParentInKeycloak = false;
            var insertedItemStatus = ItemStatus.Unprocessed;
            (Resource resource, insertedQueueItem, parentQueueItem, _) = await Setup_QueueItem_Async(isDevice, insertedItemStatus, action, persistParentInKeycloak);

            var expectedStatus = ItemStatus.Failed;

            // Act
            await Assert.ThrowsAsync<QueueItemsProcessFailedException>(_processQueueItemsJob.ProcessAsync);

            // Assert
            await AssertUpsertItemProcessedFromQueueAsync(resource, action, expectedStatus);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(insertedQueueItem, parentQueueItem);
        }   
    }

    [Theory]
    [InlineData(ItemStatus.Unprocessed)]
    [InlineData(ItemStatus.Failed)]
    public async Task ProcessQueueItems_ShouldSuccess_IfDeviceAddAction_AndNodeParentProcessed(ItemStatus deviceStatus)
    { 
        QueueItem? insertedQueueItem = null;
        QueueItem? parentQueueItem = null;
        List<string> keycloakIds = new List<string>();

        try
        {
            // Arrange
            var isDevice = true;
            var action = Actions.Upsert;
            var parentStatus = ItemStatus.Processed;
            var persistParentInKeycloak = true;
            (Resource resource, insertedQueueItem, parentQueueItem, string parentKeycloakId) = await Setup_QueueItem_Async(isDevice, deviceStatus, action, persistParentInKeycloak, parentStatus);
            keycloakIds.Add(parentKeycloakId);

            var expectedStatus = ItemStatus.Processed;

            // Act
            await _processQueueItemsJob.ProcessAsync();

            // Assert
            keycloakIds.Insert(0,resource.Id);
            await AssertUpsertItemProcessedFromQueueAsync(resource, action, expectedStatus, parentKeycloakId);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(insertedQueueItem, parentQueueItem, keycloakIds.ToArray());
        }   
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ProcessQueueItem_ShouldSuccess_IfNodeDeleteAction(bool persistKeycloak)
    { 
        QueueItem? insertedQueueItem = null;
        List<string> keycloakIds = new List<string>();

        try
        {
            // Arrange
            var isDevice = false;
            var insertedItemStatus = ItemStatus.Unprocessed;
            var action = Actions.Delete; 
            (Resource resource, insertedQueueItem, _, _) = await Setup_QueueItem_Async(isDevice, insertedItemStatus, action, persistKeycloak);
            keycloakIds.Add(resource.Id);

            // Act
            await _processQueueItemsJob.ProcessAsync();

            // Assert
            await AssertDeleteItemProcessedFromQueueAsync(resource);

            keycloakIds.Remove(resource.Id);
            insertedQueueItem = null;
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(insertedQueueItem, null, keycloakIds.ToArray());  
        }   
    }
    
    [Fact]
    public async Task ProcessQueueItem_ShouldFail_IfNodeUpsertAfterDeleteActionNotProcessed_And_DeleteConlictResource()
    { 
        QueueItem? insertedQueueItem = null;
        List<string> keycloakIds = new List<string>();

        try
        {
            // Arrange
            var nodeResource = SeedDevices.NodeResource();
            var operationResult = await CreateResourceAsync(nodeResource);

            keycloakIds.Add(nodeResource.Id);
            var insertedItemStatus = ItemStatus.Unprocessed;
            var expectedStatus = ItemStatus.Failed;
            var action = Actions.Upsert;

            nodeResource.Id = Guid.NewGuid().ToString();

            insertedQueueItem = await InsertKeycloakQueueItemAsync(nodeResource, insertedItemStatus, action, PriorityLevel.High);

            // Act
            await Assert.ThrowsAsync<QueueItemsProcessFailedException>(_processQueueItemsJob.ProcessAsync);

            // Assert
            await AssertUpsertItemProcessedFromQueueAsync(nodeResource, action, expectedStatus);

            var opGetKeycloakResource = await _resourceClient.GetResourceAsync(keycloakIds[0]);
            Assert.True(opGetKeycloakResource.HasErrors, "Resource should not exist in Keycloak after processing failed.");

            keycloakIds.RemoveAt(0);
        }
        finally
        {
            // Cleanup
            await Handle_Rollback_Async(insertedQueueItem, null, keycloakIds.ToArray());
        }   
    }

    private async Task<(Resource queueItemResource, QueueItem insertedQueueItem, QueueItem? parentQueueItem, string parentKeycloakId)> Setup_QueueItem_Async(bool isDevice, ItemStatus itemStatus, Actions action, bool persistKeycloak = false, ItemStatus parentStatus = ItemStatus.Processed)
    {
        await CleanQueueAsync();
        var resource = SeedDevices.NodeResource();
        var priority = GetPriorityLevel(isDevice);

        if (isDevice)
        {
            return await Setup_Device_Async(resource, itemStatus, action, parentStatus, persistKeycloak);
        }
        else
        {
            var insertedQueueItem = await InsertKeycloakQueueItemAsync(resource, itemStatus, action, priority, persistKeycloak);

            return (resource, insertedQueueItem, null, resource.ParentId!);
        }
    }

    private async Task<(Resource deviceResource, QueueItem deviceQueueItem, QueueItem parentQueueItem, string parentKeycloakId)> Setup_Device_Async(Resource parentResource, ItemStatus itemStatus, Actions action, ItemStatus parentStatus, bool persistKeycloak)
    {
        var deviceResource = SeedDevices.DeviceResource(parentResource!.Name);

        var parentQueueItem = await InsertKeycloakQueueItemAsync(parentResource!, parentStatus, Actions.Upsert, PriorityLevel.High, persistKeycloak);
        var deviceQueueItem = await InsertKeycloakQueueItemAsync(deviceResource!, itemStatus, action, PriorityLevel.Low);

        return (deviceResource, deviceQueueItem, parentQueueItem, parentResource.Id);
    }

    private async Task Handle_Rollback_Async(QueueItem? queueItem, QueueItem? parentQueueItem = null, string[]? keycloakIds = null)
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

    private async Task AssertDeleteItemProcessedFromQueueAsync(Resource resource)
    {
        var queueItemList = await GetWhereAsync<QueueItem>(x => x.ThingId == resource.Name);
        Assert.Empty(queueItemList);

        var opGetKeycloakResource = await GetResourceAsync(resource.Id);

        Assert.True(opGetKeycloakResource.HasErrors);
    }

    private async Task AssertUpsertItemProcessedFromQueueAsync(Resource resource, Actions expectedAction, ItemStatus expectedStatus, string parentId = "")
    {
        var getQueueItem = await GetQueueItemAsync(resource.Name);

        Assert.Equal(expectedAction, getQueueItem.Action);
        Assert.Equal(expectedStatus, getQueueItem.ItemStatus);

        if (expectedStatus == ItemStatus.Processed)
        {
            var opGetKeycloakResource = await GetResourceAsync(resource.Id);
            Assert.True(opGetKeycloakResource.IsSuccess);
            AssertEqualResource(resource, opGetKeycloakResource.Result!, parentId);
        }
    }

    private void AssertEqualResource(Resource expected, Resource actual, string parentId)
    {
        Assert.Equal(expected.Id, actual.Id);
        Assert.Equal(expected.Name, actual.Name);
        Assert.Equal(expected.DisplayName, actual.DisplayName);
        Assert.Equal(expected.Type, actual.Type);
        Assert.Equivalent(expected.Uris, actual.Uris);
        Assert.Equivalent(expected.Scopes, actual.Scopes);
        Assert.Equal(parentId, actual.ParentId);
    }

    private PriorityLevel GetPriorityLevel(bool isDevice)
    {
        return isDevice ? PriorityLevel.Low : PriorityLevel.High;
    }
}