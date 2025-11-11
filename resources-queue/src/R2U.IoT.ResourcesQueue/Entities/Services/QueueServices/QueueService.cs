using DAE.Authentication.Common.Entities;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DTx.Base.Common.ErrorHandler;
using DTx.Base.Common.Misc;
using DTx.Base.Common.OperationResultBase;
using DTx.Base.Domain.Common;
using DTx.Base.Infrastructure.Common;
using R2U.IoT.ResourcesQueue.Constants;
using R2U.IoT.ResourcesQueue.Endpoints.ConsistencyResourceEndpoints;
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2U.IoT.ResourcesQueue.Entities.Data.Enums;
using R2U.IoT.ResourcesQueue.Entities.Exceptions;
using R2U.IoT.ResourcesQueue.Entities.Services.QueueService.Interfaces;
using R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob;
using System.Text.Json;

namespace R2U.IoT.ResourcesQueue.Entities.Services.QueueService;

public class QueueService
(
    IUnitOfWork unitOfWork,
    ILogger<QueueService> logger
) : IQueueService
{
    private static string Location(string method) => $"{nameof(QueueService)}.{method}";
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ILogger<QueueService> _logger = logger;
    private readonly BaseRepository<ResourcesQueueDbContext, IBaseRepository<QueueItem, Guid>, QueueItem, Guid> _queueItemRepository =
        (BaseRepository<ResourcesQueueDbContext, IBaseRepository<QueueItem, Guid>, QueueItem, Guid>)unitOfWork.Repository<QueueItem>();

    public async Task<IOperationResult<List<QueueItem>>> GetKeycloakNotProcessedQueueItemsByPriorityAsync(PriorityLevel priorityLevel)
    {
        return await _unitOfWork.GetWhereAsync<QueueItem>(x => (x.Action == Actions.Upsert || x.Action == Actions.Delete) && x.ItemStatus != ItemStatus.Processed && x.Priority == priorityLevel);
    }

    public async Task<IOperationResult<List<QueueItem>>> GetInconsistentUnprocessedItemsAsync(PriorityLevel priorityLevel, int maxRetriesPerUnresponsiveItem, int maxRetriesPerInconsistentItem)
    {
        return await _unitOfWork.GetWhereAsync<QueueItem>(x =>
            ((x.Action == Actions.DeviceInconsistency && x.Retries <= maxRetriesPerInconsistentItem)
            || (x.Action == Actions.DeviceUnresponsive && x.Retries <= maxRetriesPerUnresponsiveItem))
            && x.ItemStatus != ItemStatus.Failed
            && x.Priority == priorityLevel);
    }

    public async Task<IOperationResult<List<Guid>>> GetInconsistentMaxRetriedProcessedAsync(int maxRetriesPerUnresponsiveItem, int maxRetriesPerInconsistentItem)
    {
        return await _queueItemRepository.GetWhereAsync(predicate: x =>
            ((x.Action == Actions.DeviceInconsistency && x.Retries > maxRetriesPerInconsistentItem)
            || (x.Action == Actions.DeviceUnresponsive && x.Retries > maxRetriesPerUnresponsiveItem))
            && x.ItemStatus == ItemStatus.Processed, selector: x => x.Id, asNoTracking: false, ignoreQueryFilter: true);
    }

    public async Task<IOperationResult<bool>> IsPriorityProcessedResourceAsync(string thingId)
    {
        var opGetResult = await _unitOfWork.FindFirstAsync<QueueItem>(x => x.ThingId == thingId && (x.Action == Actions.Upsert || x.Action == Actions.Delete));

        if (opGetResult.IsSuccess)
        {
            var item = opGetResult.Result!;

            return new OperationResult<bool>(item.Priority == PriorityLevel.High && item.ItemStatus == ItemStatus.Processed && item.Action == Actions.Upsert);
        }

        return new OperationResult<bool>(Error.NotFound($"{Location(nameof(IsPriorityProcessedResourceAsync))}: {ErrorMessages.NotFoundItem}"));
    }

    public async Task<IVoidOperationResult> UpdateStatusFailedAsync(Guid queueItemId)
    {
        var opResult = new VoidOperationResult();
        string methodLocation = Location(nameof(UpdateStatusFailedAsync));

        var getQueueItem = await _unitOfWork.FindFirstAsync<QueueItem>(x => x.Id == queueItemId);

        if (!getQueueItem.IsSuccess)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplate, methodLocation, ErrorMessages.NotFoundItem);

            return opResult.AddError(Error.NotFound($"{methodLocation}: {ErrorMessages.NotFoundItem}"));
        }

        var itemToUpdate = getQueueItem.Result!;

        if (itemToUpdate.ItemStatus == ItemStatus.Failed)
        {
            return opResult;
        }

        itemToUpdate.ItemStatus = ItemStatus.Failed;

        var opUpdateResult = await _unitOfWork.UpdateAsync(getQueueItem.Result!);

        if (opUpdateResult.HasErrors)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplate, methodLocation, ErrorMessages.FailedUpdateFromQueue);

            return opResult.AddErrorsFrom(opUpdateResult);
        }

        return opResult;
    }

    public async Task<IVoidOperationResult> UpdateStatusFailedAsync(List<Guid> queueItemIds)
    {
        var opResult = new VoidOperationResult();
        string methodLocation = Location(nameof(UpdateStatusFailedAsync));

        var executeUpdateOpResult = await _queueItemRepository
        .BulkUpdateAsync(q =>
            queueItemIds!.Contains(q.Id)
            && q.ItemStatus != ItemStatus.Failed, x => x
        .SetProperty(q => q.ItemStatus, q => ItemStatus.Failed));

        if (!executeUpdateOpResult.IsSuccess)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplate, methodLocation,
                ProcessUnresponsiveItemsJobErrors.FailedToUpdateQueueItems(queueItemIds));

            return opResult.AddError(ProcessUnresponsiveItemsJobErrors.FailedToUpdateQueueItems(queueItemIds));
        }

        return opResult;
    }

    public async Task<IVoidOperationResult> UpdateStatusProcessedAsync(Guid queueItemId)
    {
        var opResult = new VoidOperationResult();
        string methodLocation = Location(nameof(UpdateStatusProcessedAsync));

        var getQueueItem = await _unitOfWork.FindFirstAsync<QueueItem>(x => x.Id == queueItemId);

        if (!getQueueItem.IsSuccess)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplate, methodLocation, ErrorMessages.NotFoundItem);

            return opResult.AddError(Error.NotFound($"{methodLocation}: {ErrorMessages.NotFoundItem}"));
        }

        var itemToUpdate = getQueueItem.Result!;

        if (itemToUpdate.Action == Actions.Delete)
        {
            var opDeleteResult = await _unitOfWork.DeleteAsync(itemToUpdate);

            if (opDeleteResult.HasErrors)
            {
                _logger.LogError(ErrorMessages.LogErrorTemplateWithDetails, methodLocation, ErrorMessages.FailedDeleteFromQueue, opDeleteResult.Errors.JoinErrorMessages());
            }

            return opResult.AddErrorsFrom(opDeleteResult);
        }

        if (itemToUpdate.ItemStatus == ItemStatus.Processed)
        {
            return opResult;
        }

        itemToUpdate.ItemStatus = ItemStatus.Processed;

        var opUpdateResult = await _unitOfWork.UpdateAsync(itemToUpdate);

        if (opUpdateResult.HasErrors)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplateWithDetails, methodLocation, ErrorMessages.FailedUpdateFromQueue, opUpdateResult.Errors.JoinErrorMessages());
        }

        return opResult.AddErrorsFrom(opUpdateResult);
    }

    public async Task<IVoidOperationResult> UpdateStatusProcessedAsync(List<Guid> queueItemIds)
    {
        var opResult = new VoidOperationResult();
        string methodLocation = Location(nameof(UpdateStatusFailedAsync));

        if(queueItemIds.None())
        {
            _logger.LogInformation($"{methodLocation}: No items to update.");

            return opResult;
        }

        var executeUpdateOpResult = await _queueItemRepository
              .BulkUpdateAsync(q =>
                  queueItemIds!.Contains(q.Id), x => x
              .SetProperty(q => q.Retries, q => q.Retries + 1)
              .SetProperty(q => q.ItemStatus, ItemStatus.Processed));

        if (!executeUpdateOpResult.IsSuccess)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplate, methodLocation,
                ProcessUnresponsiveItemsJobErrors.FailedToUpdateQueueItems(queueItemIds));

            return opResult.AddError(ProcessUnresponsiveItemsJobErrors.FailedToUpdateQueueItems(queueItemIds));
        }

        return opResult;
    }

    public async Task<IVoidOperationResult> EnqueueAddResourceActionAsync(ResourceParams resource)
    {
        var opResult = new VoidOperationResult();

        var getQueueItem = await _unitOfWork.FindFirstAsync<QueueItem>(x => x.ThingId == resource.Name && (x.Action == Actions.Upsert || x.Action == Actions.Delete));

        if (getQueueItem.IsSuccess)
        {
            await AddResourceThatExistsLogicAsync(getQueueItem.Result!, resource, opResult);

            return opResult;
        }

        var queueItemAdd = GenerateUpsertQueueItem(resource);

        var opAddResult = await _unitOfWork.AddAsync(queueItemAdd);

        if (opAddResult.HasErrors)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplate, Location(nameof(EnqueueAddResourceActionAsync)), ErrorMessages.FailedAddToQueue);
        }

        return opResult.AddErrorsFrom(opAddResult);
    }

    public async Task<IVoidOperationResult> AddParentKeycloakQueueItemAlreadyProcessedAsync(Resource parentResource)
    {
        var opResult = new VoidOperationResult();

        var resourceParams = new ResourceParams(
            parentResource!.Id,
            parentResource!.Name,
            parentResource!.DisplayName,
            parentResource!.Type,
            parentResource!.Uris,
            parentResource!.Scopes,
            parentResource!.ParentId,
            parentResource!.ParentName
        );

        var queueItemAdd = GenerateUpsertQueueItem(resourceParams, status: ItemStatus.Processed);

        var opAddResult = await _unitOfWork.AddAsync(queueItemAdd);

        if (opAddResult.HasErrors)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplateWithDetails,
                Location(nameof(AddParentKeycloakQueueItemAlreadyProcessedAsync)),
                ErrorMessages.FailedAddToQueue,
                opAddResult.Errors.JoinErrorMessages()
            );
        }

        return opResult.AddErrorsFrom(opAddResult);
    }

    public async Task<IVoidOperationResult> EnqueueAddConsistencyResourceActionAsync(string thingId, DeviceConsistencyRequestBody data)
    {
        var opResult = new VoidOperationResult();

        var getQueueItem = await _unitOfWork.FindFirstAsync<QueueItem>(x => x.ThingId == thingId && x.Action == Actions.DeviceInconsistency);

        if (data.Action == ConsistencyActions.BIRTH)
        {
            await RemoveInconsistentDeviceFromQueueAsync(getQueueItem.Result!, opResult);
        }
        else if (data.Action == ConsistencyActions.REBIRTH)
        {
            await AddInconsistentDeviceToQueueAsync(thingId, getQueueItem.Result!, data, opResult);
        }

        _logger.LogInformation("{Location}: EnqueueAddConsistencyResourceActionAsync for {ThingId} with data {Data}", Location(nameof(EnqueueAddConsistencyResourceActionAsync)), thingId, data);

        return opResult;
    }

    public async Task<IVoidOperationResult> EnqueueDeleteResourceActionAsync(string thingId)
    {
        var opResult = new VoidOperationResult();

        var getInconsitentQueueItem = await _unitOfWork.ExecuteDeleteWhereAsync<QueueItem>(x => x.ThingId == thingId && (x.Action == Actions.DeviceInconsistency || x.Action == Actions.DeviceUnresponsive));

        if (getInconsitentQueueItem.HasErrors)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplateWithDetails, Location(nameof(EnqueueDeleteResourceActionAsync)), ErrorMessages.FailedDeleteFromQueue, getInconsitentQueueItem.Errors.JoinErrorMessages());

            opResult.AddErrorsFrom(getInconsitentQueueItem);
        }

        _logger.LogInformation("{Location}: Deleted inconsistent items for ThingId: {ThingId}", Location(nameof(EnqueueDeleteResourceActionAsync)), thingId);

        var getQueueItem = await _unitOfWork.FindFirstAsync<QueueItem>(x => x.ThingId == thingId && (x.Action == Actions.Upsert || x.Action == Actions.Delete));

        if (getQueueItem.IsSuccess)
        {
            await DeleteResourceThatExistsLogicAsync(getQueueItem.Result!, opResult);

            return opResult;
        }

        var queueItemDelete = GenerateDeleteQueueItem(thingId);

        var opAddResult = await _unitOfWork.AddAsync(queueItemDelete);

        if (opAddResult.HasErrors)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplate, Location(nameof(EnqueueDeleteResourceActionAsync)), ErrorMessages.FailedAddToQueue);
        }

        return opResult.AddErrorsFrom(opAddResult);
    }

    private async Task AddResourceThatExistsLogicAsync(QueueItem queueItem, ResourceParams resourceParams, VoidOperationResult opResult)
    {
        var action = Actions.Upsert;
        var queueItemToUpdate = GenerateUpsertQueueItem(resourceParams, queueItem, action);

        var opUpdateResult = await _unitOfWork.UpdateAsync(queueItemToUpdate);

        if (opUpdateResult.HasErrors)
        {
            opResult.AddErrorsFrom(opUpdateResult);
            string errorMessages = opUpdateResult.Errors.JoinErrorMessages();

            _logger.LogError(ErrorMessages.LogErrorTemplateWithDetails, Location(nameof(AddResourceThatExistsLogicAsync)), ErrorMessages.FailedUpdateFromQueue, errorMessages);

            throw new UpdateFailedException($"{Location(nameof(AddResourceThatExistsLogicAsync))}: Failed to update item from the queue. {errorMessages}");
        }
    }

    private async Task DeleteResourceThatExistsLogicAsync(QueueItem queueItem, VoidOperationResult opResult)
    {
        string methodLocation = Location(nameof(DeleteResourceThatExistsLogicAsync));

        if (queueItem.Action == Actions.Delete)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplate, methodLocation, ErrorMessages.DeleteItemAlreadyExists);
            opResult.AddError(Error.Conflict($"{methodLocation}: {ErrorMessages.DeleteItemAlreadyExists}"));

            return;
        }

        var queueItemToUpdate = GenerateDeleteQueueItem(queueItem.ThingId, queueItem);

        var opUpdateResult = await _unitOfWork.UpdateAsync(queueItemToUpdate);

        if (opUpdateResult.HasErrors)
        {
            string errorMessages = opUpdateResult.Errors.JoinErrorMessages();
            _logger.LogError(ErrorMessages.LogErrorTemplateWithDetails, methodLocation, ErrorMessages.FailedUpdateFromQueue, errorMessages);

            opResult.AddErrorsFrom(opUpdateResult);

            throw new UpdateFailedException($"{methodLocation}: Failed to update item from the queue. {errorMessages}");
        }
    }

    private async Task AddInconsistentDeviceToQueueAsync(string thingId, QueueItem? queueItem, DeviceConsistencyRequestBody deviceConsistencyRequestBody, VoidOperationResult opResult)
    {
        string methodLocation = Location(nameof(AddInconsistentDeviceToQueueAsync));

        if (queueItem == null)
        {
            var queueItemAdd = GenerateInconsistentDeviceQueueItem(thingId, deviceConsistencyRequestBody);

            var opAddResult = await _unitOfWork.AddAsync(queueItemAdd);

            if (opAddResult.HasErrors)
            {
                opResult.AddErrorsFrom(opAddResult);
                _logger.LogError(ErrorMessages.LogErrorTemplateWithDetails, methodLocation, ErrorMessages.FailedAddToQueue, opAddResult.Errors.JoinErrorMessages());
            }

            return;
        }

        if (queueItem.ItemStatus != ItemStatus.Processed)
        {
            _logger.LogInformation(ErrorMessages.LogErrorTemplate, methodLocation, ErrorMessages.InconsistencyItemAlreadyExists);

            return;
        }

        queueItem.ItemStatus = ItemStatus.Unprocessed;

        var opUpdateResult = await _unitOfWork.UpdateAsync(queueItem);

        if (opUpdateResult.HasErrors)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplateWithDetails, methodLocation, ErrorMessages.FailedUpdateFromQueue, opUpdateResult.Errors.JoinErrorMessages());
            opResult.AddErrorsFrom(opUpdateResult);

            throw new UpdateFailedException($"{methodLocation}: {ErrorMessages.FailedUpdateFromQueue} {opUpdateResult.Errors}");
        }
    }

    private async Task RemoveInconsistentDeviceFromQueueAsync(QueueItem? queueItem, VoidOperationResult opResult)
    {
        string methodLocation = Location(nameof(RemoveInconsistentDeviceFromQueueAsync));

        if (queueItem == null)
        {
            _logger.LogInformation("{Location}: Device not found in the queue.", methodLocation);

            return;
        }

        var opDeleteResult = await _unitOfWork.DeleteAsync(queueItem);

        if (opDeleteResult.HasErrors)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplateWithDetails, methodLocation, ErrorMessages.FailedDeleteFromQueue, opDeleteResult.Errors.JoinErrorMessages());

            opResult.AddErrorsFrom(opDeleteResult);
        }
    }

    private static QueueItem GenerateInconsistentDeviceQueueItem(string thingId, DeviceConsistencyRequestBody deviceConsistencyRequestBody)
    {
        return new QueueItem
        {
            ItemStatus = ItemStatus.Unprocessed,
            Action = Actions.DeviceInconsistency,
            ThingId = thingId,
            Priority = PriorityLevel.Low,
            JsonData = JsonSerializer.Serialize(deviceConsistencyRequestBody.JsonData),
        };
    }

    private static QueueItem GenerateUpsertQueueItem(ResourceParams resourceParams, QueueItem? queueItemToUpdate = null, Actions action = Actions.Upsert, ItemStatus status = ItemStatus.Unprocessed)
    {
        var priority = CalculatePriority(resourceParams);
        var jsonData = JsonSerializer.Serialize(resourceParams);

        if (queueItemToUpdate != null)
        {
            queueItemToUpdate.ItemStatus = status;
            queueItemToUpdate.Action = action;
            queueItemToUpdate.Priority = priority;
            queueItemToUpdate.JsonData = jsonData;

            return queueItemToUpdate;
        }

        var queueItemToAdd = new QueueItem
        {
            ItemStatus = status,
            Action = action,
            ThingId = resourceParams.Name,
            Priority = priority,
            JsonData = jsonData,
        };

        return queueItemToAdd;
    }

    private static QueueItem GenerateDeleteQueueItem(string thingId, QueueItem? queueItemToUpdate = null)
    {
        if (queueItemToUpdate != null)
        {
            queueItemToUpdate.ItemStatus = ItemStatus.Unprocessed;
            queueItemToUpdate.Action = Actions.Delete;
            queueItemToUpdate.Priority = PriorityLevel.Low;
            queueItemToUpdate.JsonData = "{}";

            return queueItemToUpdate;
        }

        var queueItem = new QueueItem
        {
            ItemStatus = ItemStatus.Unprocessed,
            Action = Actions.Delete,
            ThingId = thingId,
            Priority = PriorityLevel.Low,
            JsonData = "{}",
        };

        return queueItem;
    }

    public async Task<IVoidOperationResult> SaveUnresponsiveItemAsync(List<DittoDevice> devices, string deviceType)
    {
        var opResult = new VoidOperationResult();

        if (devices.None()) return opResult;
        string methodLocation = Location(nameof(SaveUnresponsiveItemAsync));

        List<string> items = [.. devices.Select(device => device.ThingId)];

        PriorityLevel priorityLevel = deviceType switch
        {
            ConstantStrings.NODE_DEVICE_TYPE => PriorityLevel.High,
            _ => PriorityLevel.Low
        };

        var existingItemsOpResult = await _queueItemRepository
            .GetWhereAsync(q =>
            items.Contains(q.ThingId)
            && (q.Action == Actions.DeviceInconsistency
            || q.Action == Actions.DeviceUnresponsive), q => q.ThingId);

        if (!existingItemsOpResult.IsSuccess)
        {
            Error error = ProcessUnresponsiveItemsJobErrors.FailedToRetrieveQueueItems();
            _logger.LogError(ErrorMessages.LogErrorTemplate, methodLocation, error.PublicDescription);

            return opResult.AddError(error);
        }

        var addInconsistentItemsOpResult = await _queueItemRepository
            .AddRangeAsync([.. items
            .Select(id => new QueueItem
            {
                ThingId = id,
                Action = Actions.DeviceUnresponsive,
                ItemStatus = ItemStatus.Unprocessed,
                Retries = 0,
                Priority = priorityLevel,
                JsonData = "{}"
            })]);

        if (!addInconsistentItemsOpResult.IsSuccess)
        {
            Error error = ProcessUnresponsiveItemsJobErrors.FailedToSaveUnresponsiveItems([.. items]);
            _logger.LogError(ErrorMessages.LogErrorTemplate, methodLocation, error.PublicDescription);

            return opResult.AddError(error);
        }

        _logger.LogInformation("{Location}: Unresponsive items saved successfully for {DeviceType} with IDs: {ThingIds}", methodLocation, deviceType, string.Join(", ", items));

        return opResult;
    }

    private static PriorityLevel CalculatePriority(ResourceParams resource)
    {
        var priority = resource.Uris.Any(x => x.StartsWith(ConstantStrings.NodeUriPrefix)) ? PriorityLevel.Low : PriorityLevel.High;

        return priority;
    }

    public async Task<IVoidOperationResult> DeleteUnresponsiveOrInconsistentItemsAsync(List<string> notFoundThingIds)
    {
        var operationResult = new VoidOperationResult();

        if (notFoundThingIds.None())
        {
            _logger.LogInformation("{Location}: No items to delete.", Location(nameof(DeleteUnresponsiveOrInconsistentItemsAsync)));

            return operationResult;
        }

        IOperationResult<int> deleteItemsOpResult = await _queueItemRepository
            .ExecuteDeleteWhereAsync(q =>
                notFoundThingIds.Contains(q.ThingId)
                && (q.Action == Actions.DeviceInconsistency
                || q.Action == Actions.DeviceUnresponsive),
                ignoreQueryFilter: true);

        if(deleteItemsOpResult.IsSuccess && deleteItemsOpResult.Result != notFoundThingIds.Count)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplate, Location(nameof(DeleteUnresponsiveOrInconsistentItemsAsync)),
                ErrorMessages.NotAllItemsDeleted(notFoundThingIds.Count, deleteItemsOpResult.Result));

            return operationResult.AddError(
                Error.NotFound($"{Location(nameof(DeleteUnresponsiveOrInconsistentItemsAsync))}: Not all items were deleted. Expected: {notFoundThingIds.Count}, Deleted: {deleteItemsOpResult.Result}"));
        }

        return operationResult.AddErrorsFrom(deleteItemsOpResult);
    }
}