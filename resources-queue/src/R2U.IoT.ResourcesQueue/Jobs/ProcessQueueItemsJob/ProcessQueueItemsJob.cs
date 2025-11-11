using System.Text.Json;
using DAE.Authentication.Client.Resource;
using DAE.Authentication.Common.Entities;
using DTx.Base.Common.ErrorHandler;
using DTx.Base.Common.OperationResultBase;
using Hangfire;
using R2U.Authentication.Common;
using R2U.IoT.ResourcesQueue.Constants;
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2U.IoT.ResourcesQueue.Entities.Data.Enums;
using R2U.IoT.ResourcesQueue.Entities.Exceptions;
using R2U.IoT.ResourcesQueue.Entities.Services.QueueService.Interfaces;
using R2U.IoT.ResourcesQueue.Jobs.ProcessQueueItemsJob.Interfaces;

namespace R2U.IoT.ResourcesQueue.Jobs.ProcessQueueItemsJob;

public class ProcessQueueItemsJob(
    IQueueService queueService,
    IResourceManager<MarkResourceClient> resourceManager,
    ILogger<ProcessQueueItemsJob> logger
) : IProcessQueueItemsJob
{
    private readonly IQueueService _queueService = queueService;
    private readonly IResourceManager<MarkResourceClient> _resourceManager = resourceManager;
    private readonly ILogger<ProcessQueueItemsJob> _logger = logger;
    private static string location(string method) => $"{nameof(ProcessQueueItemsJob)}.{method}";

    [DisableConcurrentExecution(0)]
    public async Task ProcessAsync()
    {
        var highPriorityList = await GetQueueItemsListByPriorityAsync(PriorityLevel.High);

        var processItemsListWithHighPriorityLevelOpResult = await ProcessItemsListAsync(highPriorityList, PriorityLevel.High);

        var lowPriorityList = await GetQueueItemsListByPriorityAsync(PriorityLevel.Low);

        var processItemsListWithLowPriorityLevelOpResult = await ProcessItemsListAsync(lowPriorityList, PriorityLevel.Low);

        TreatProcessItemsResult(processItemsListWithHighPriorityLevelOpResult, processItemsListWithLowPriorityLevelOpResult, location(nameof(ProcessAsync)));
    }

    private static void TreatProcessItemsResult(IVoidOperationResult highPriorityOpResult, IVoidOperationResult lowPriorityOpResult, string location)
    {
        var errors = new List<string>();

        if (!highPriorityOpResult.IsSuccess)
        {
            errors.Add($"{ErrorMessages.FailedProcessHighPriorityItems}: {string.Join("; ", highPriorityOpResult.Errors)}");
        }

        if (!lowPriorityOpResult.IsSuccess)
        {
            errors.Add($"{ErrorMessages.FailedProcessLowPriorityItems}: {string.Join("; ", lowPriorityOpResult.Errors)}");
        }

        if (errors.Any())
        {
            throw new QueueItemsProcessFailedException($"{location}: {string.Join(" ", errors)}");
        }
    }

    private async Task<List<QueueItem>> GetQueueItemsListByPriorityAsync(PriorityLevel priorityLevel)
    {
        IOperationResult<List<QueueItem>>? opResult = null;

        if (priorityLevel == PriorityLevel.High)
        {
            opResult = await _queueService.GetKeycloakNotProcessedQueueItemsByPriorityAsync(PriorityLevel.High);
        }
        else
        {
            opResult = await _queueService.GetKeycloakNotProcessedQueueItemsByPriorityAsync(PriorityLevel.Low);
        }

        if (opResult.HasErrors)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplate, location(nameof(GetQueueItemsListByPriorityAsync)), ErrorMessages.FailedGetkeycloakNotProcessedItemsList);
            throw new GetQueueItemsException($"{location(nameof(GetQueueItemsListByPriorityAsync))}: {ErrorMessages.FailedGetkeycloakNotProcessedItemsList}");
        }

        return opResult.Result!;
    }

    private async Task<IVoidOperationResult> ProcessItemsListAsync(List<QueueItem> itemsList, PriorityLevel priorityLevel)
    {
        var opResult = new VoidOperationResult();

        foreach (var queueItem in itemsList)
        {
            var result = await ProcessActionAsync(queueItem, priorityLevel);
            opResult.AddErrors(result.Errors);
        }

        return opResult;
    }

    private async Task<IVoidOperationResult> ProcessActionAsync(QueueItem queueItem, PriorityLevel priorityLevel)
    {
        var success = true;
        var opResult = new VoidOperationResult();

        switch (queueItem.Action)
        {
            case Actions.Upsert:
                var opAddResourceResult = await UpsertResourceAsync(queueItem.JsonData, priorityLevel);
                success = opAddResourceResult.IsSuccess;

                if (!success)
                {
                    opResult.AddError(Error.Failure($"{location(nameof(ProcessActionAsync))}: {ErrorMessages.FailedUpsertKeycloakResourceById(queueItem.ThingId)}"));
                    opResult.AddErrors(opAddResourceResult.Errors);

                    if (opAddResourceResult.Errors.AnyConflict())
                    {
                        await RemoveConflictResourceAsync(queueItem.ThingId);
                    }
                }

                break;
            case Actions.Delete:
                var opDeleteResourceResult = await DeleteResourceAsync(queueItem.ThingId);

                success = opDeleteResourceResult.IsSuccess || opDeleteResourceResult.Errors.Any(e => e.Type == ErrorType.NotFound);

                if (!success)
                {
                    opResult.AddError(Error.Failure($"{location(nameof(ProcessActionAsync))}:{ErrorMessages.FailedDeleteFromQueueWithId(queueItem.ThingId)}"));
                    opResult.AddErrors(opDeleteResourceResult.Errors);
                }

                break;
            default:
                _logger.LogError(ErrorMessages.LogErrorTemplate, location(nameof(ProcessActionAsync)), ErrorMessages.UnknownAction);
                success = false;
                break;
        }

        if (!success)
        {
            await _queueService.UpdateStatusFailedAsync(queueItem.Id);
        }
        else
        {
            await _queueService.UpdateStatusProcessedAsync(queueItem.Id);
        }

        return opResult;
    }

    private async Task RemoveConflictResourceAsync(string thingId)
    {
        var opDeleteResult = await _resourceManager.DeleteResourceByNameAsync(thingId);

        if (opDeleteResult.HasErrors)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplateWithDetails, location(nameof(RemoveConflictResourceAsync)), ErrorMessages.FailedDeleteFromQueueWithId(thingId), string.Join(", ", opDeleteResult.Errors));
        }
    }

    private async Task<IVoidOperationResult> UpsertResourceAsync(string jsonData, PriorityLevel priorityLevel)
    {
        try
        {
            var resource = JsonSerializer.Deserialize<ResourceParams>(jsonData);

            if (resource == null)
            {
                return new VoidOperationResult().AddError(Error.Failure($"{location(nameof(UpsertResourceAsync))}: ResourceParams are null."));
            }

            if (priorityLevel == PriorityLevel.Low)
            {
                var opProcessedParentResource = await ValidateParentResourceAsync(resource.ParentName!);

                if (!opProcessedParentResource)
                {
                    return new VoidOperationResult().AddError(Error.Failure($"{location(nameof(UpsertResourceAsync))}: Parent resource was not processed."));
                }
            }

             var updateResourceOpResult = await _resourceManager.UpdateResourceAsync(
                resource.Id,
                resource.Name,
                resource.DisplayName,
                resource.Uris,
                ResourceTypesExtensions.GetAppliedScopesAsString(ResourceTypes.Device),
                null,
                resource.ParentName,
                resource.Type
            );

            return updateResourceOpResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ErrorMessages.LogErrorTemplateWithDetails, location(nameof(UpsertResourceAsync)), ErrorMessages.FailedUpsertKeycloakResource, ex.Message);
            return new VoidOperationResult().AddError(Error.Failure($"{location(nameof(UpsertResourceAsync))}: {ErrorMessages.FailedUpsertKeycloakResource} {ex.Message}"));
        }
    }

    private async Task<IVoidOperationResult> DeleteResourceAsync(string thingId)
    {
        var opDeleteResult = await _resourceManager.DeleteResourceByNameAsync(thingId);

        if (opDeleteResult.HasErrors)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplateWithDetails, location(nameof(DeleteResourceAsync)), ErrorMessages.FailedDeleteKeycloakResource, opDeleteResult.Errors);
        }

        return opDeleteResult;
    }

    private async Task<bool> ValidateParentResourceAsync(string parentId)
    {
        var opProcessedParentResource = await _queueService.IsPriorityProcessedResourceAsync(parentId);

        if (opProcessedParentResource.Errors.AnyNotFound())
        {
            var listResource = new List<string> { parentId };

            var getParetResourceOpResult = await _resourceManager.GetResourcesByNamesAsync(listResource);

            if (getParetResourceOpResult.HasErrors || getParetResourceOpResult.Result == null)
            {
                _logger.LogError(ErrorMessages.LogErrorTemplate, location(nameof(ValidateParentResourceAsync)), ErrorMessages.FailedGetParentResource);
                return false;
            }

            var parentResource = getParetResourceOpResult.Result.FirstOrDefault();

            var addParentResourceOpResult = await _queueService.AddParentKeycloakQueueItemAlreadyProcessedAsync(parentResource!);

            if (addParentResourceOpResult.HasErrors)
            {
                _logger.LogError(ErrorMessages.LogErrorTemplate, location(nameof(ValidateParentResourceAsync)), ErrorMessages.FailedAddParentResource);
                return false;
            }

            return true;
        }

        return opProcessedParentResource.Result!;
    }
}