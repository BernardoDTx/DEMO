using DAE.Authentication.Common.Entities;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DTx.Base.Common.OperationResultBase;
using DTx.Base.Common.ServicesLifeTime;
using R2U.IoT.ResourcesQueue.Endpoints.ConsistencyResourceEndpoints;
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2U.IoT.ResourcesQueue.Entities.Data.Enums;

namespace R2U.IoT.ResourcesQueue.Entities.Services.QueueService.Interfaces;

public interface IQueueService : IMarkScoped
{
    Task<IVoidOperationResult> EnqueueDeleteResourceActionAsync(string thingId);

    Task<IVoidOperationResult> EnqueueAddResourceActionAsync(ResourceParams resource);

    Task<IVoidOperationResult> AddParentKeycloakQueueItemAlreadyProcessedAsync(Resource parentResource);

    Task<IVoidOperationResult> EnqueueAddConsistencyResourceActionAsync(string thingId, DeviceConsistencyRequestBody data);

    Task<IVoidOperationResult> UpdateStatusFailedAsync(Guid queueItemId);

    Task<IVoidOperationResult> UpdateStatusFailedAsync(List<Guid> queueItemIds);

    Task<IVoidOperationResult> UpdateStatusProcessedAsync(Guid queueItemId);

    Task<IVoidOperationResult> UpdateStatusProcessedAsync(List<Guid> queueItemIds);

    Task<IOperationResult<List<QueueItem>>> GetKeycloakNotProcessedQueueItemsByPriorityAsync(PriorityLevel priorityLevel);

    Task<IOperationResult<bool>> IsPriorityProcessedResourceAsync(string thingId);

    Task<IOperationResult<List<QueueItem>>> GetInconsistentUnprocessedItemsAsync(PriorityLevel priorityLevel, int maxRetriesPerUnresponsiveItem, int maxRetriesPerInconsistentItem);

    Task<IOperationResult<List<Guid>>> GetInconsistentMaxRetriedProcessedAsync(int maxRetriesPerUnresponsiveItem, int maxRetriesPerInconsistentItem);

    Task<IVoidOperationResult> SaveUnresponsiveItemAsync(List<DittoDevice> devices, string deviceType);

    Task<IVoidOperationResult> DeleteUnresponsiveOrInconsistentItemsAsync(List<string> notFoundThingIds);
}