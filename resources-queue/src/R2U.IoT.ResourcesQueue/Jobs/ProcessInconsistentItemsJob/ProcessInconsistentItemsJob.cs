using Hangfire;
using Microsoft.Extensions.Options;
using R2U.IoT.ResourcesQueue.Constants;
using DTx.Base.Common.OperationResultBase;
using R2U.IoT.ResourcesQueue.Entities.Data;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using R2U.IoT.ResourcesQueue.Entities.Data.Enums;
using R2U.IoT.ResourcesQueue.Entities.Exceptions;
using R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob;
using R2U.IoT.ResourcesQueue.Entities.Services.QueueService.Interfaces;
using R2U.IoT.ResourcesQueue.Jobs.ProcessInconsistentItemsJob.Interfaces;
using DTx.Base.Common.Misc;
using DTx.Base.Common.ErrorHandler;

namespace R2U.IoT.ResourcesQueue.Jobs.ProcessInconsistentItemsJob;

public class ProcessInconsistentItemsJob
(
    IQueueService queueService,
    IDittoClient<DittoSuperAdminClient> dittoClient,
    ILogger<ProcessInconsistentItemsJob> logger,
    IOptions<ProcessInconsistentItemsJobConfig> processInconsistentItemsJobConfigOptions,
    IOptions<ProcessUnresponsiveItemsJobConfig> processUnresponsiveItemsJobConfigOptions
) : IProcessInconsistentItemsJob
{
    private readonly IQueueService _queueService = queueService;
    private readonly ILogger<ProcessInconsistentItemsJob> _logger = logger;
    private readonly IDittoClient<DittoSuperAdminClient> _dittoClient = dittoClient;
    private readonly ProcessInconsistentItemsJobConfig _processInconsistentItemsJobConfig = processInconsistentItemsJobConfigOptions.Value;
    private readonly ProcessUnresponsiveItemsJobConfig _processUnresponsiveItemsJobConfig = processUnresponsiveItemsJobConfigOptions.Value;

    private static string Location(string method) => $"{nameof(ProcessInconsistentItemsJob)}.{method}";

    [DisableConcurrentExecution(0)]
    public async Task ProcessAsync()
    {
        VoidOperationResult opResult = new();

        opResult.AddErrorsFrom(await ProcessInconsistentItemsListAsync(PriorityLevel.High));

        await Task.Delay(TimeSpan.FromMinutes(_processInconsistentItemsJobConfig.DelayBetweenNodeAndDeviceProcessingInMinutes));

        opResult.AddErrorsFrom(await ProcessInconsistentItemsListAsync(PriorityLevel.Low));

        TreatProcessItemsResult(opResult, Location(nameof(ProcessAsync)));
    }

    private async Task<IVoidOperationResult> ProcessInconsistentItemsListAsync(PriorityLevel priority)
    {
        var operationResult = await _queueService.GetInconsistentUnprocessedItemsAsync(priority,
            _processUnresponsiveItemsJobConfig.MaxRecoveryAttemptsPerItem,
            _processInconsistentItemsJobConfig.MaxRecoveryAttemptsPerItem);

        if (operationResult.HasErrors)
        {
            _logger.LogError(ErrorMessages.LogErrorTemplate, Location(nameof(ProcessAsync)), ErrorMessages.FailedGetInconsistentItemsList);
            throw new GetQueueItemsException($"{Location(nameof(ProcessAsync))}: {ErrorMessages.FailedGetInconsistentItemsList}");
        }

        if (operationResult.Result!.None()) return new VoidOperationResult();

        return await ProcessItemsListAsync(operationResult.Result!);
    }

    private static void TreatProcessItemsResult(IVoidOperationResult processItemsListOpResult, string location)
    {
        if (!processItemsListOpResult.IsSuccess)
        {
            throw new QueueItemsProcessFailedException($"{location}: {ErrorMessages.FailedProcessInconsistentItems} {processItemsListOpResult.Errors.JoinErrorMessages()}");
        }
    }

    private async Task<IVoidOperationResult> ProcessItemsListAsync(List<QueueItem> itemsList)
    {
        var opResult = new VoidOperationResult();
        var processedQueueItems = new List<Guid>();
        var notFoundThingIds = new List<string>();

        foreach (var queueItem in itemsList)
        {
            var itemProcessResult = await ProcessActionAsync(queueItem);

            if (itemProcessResult.HasErrors && itemProcessResult.Errors.AnyNotFound())
            {
                _logger.LogError(ErrorMessages.LogErrorTemplate, Location(nameof(ProcessItemsListAsync)), itemProcessResult.Errors.JoinErrorMessages());

                notFoundThingIds.Add(queueItem.ThingId);

                continue;
            }

            processedQueueItems.Add(queueItem.Id);
            opResult.AddErrorsFrom(itemProcessResult);
        }

        return opResult
            .AddErrorsFrom(await _queueService.UpdateStatusProcessedAsync(processedQueueItems))
            .AddErrorsFrom(await _queueService.DeleteUnresponsiveOrInconsistentItemsAsync(notFoundThingIds));
    }

    private async Task<IVoidOperationResult> ProcessActionAsync(QueueItem queueItem)
    {
        switch (queueItem.Action)
        {
            case Actions.DeviceUnresponsive:
            case Actions.DeviceInconsistency:
                return await SendRebirthCommandAsync(queueItem.ThingId, queueItem.Priority);
            default:
                _logger.LogError(ErrorMessages.LogErrorTemplate, Location(nameof(ProcessActionAsync)), ErrorMessages.UnknownAction);
                break;
        }

        return new VoidOperationResult();
    }

    private async Task<IVoidOperationResult> SendRebirthCommandAsync(string thingId, PriorityLevel priorityLevel = PriorityLevel.High)
    {
        var command = priorityLevel == PriorityLevel.Low
            ? Command.DeviceRebirthCommand
            : Command.NodeRebirthCommand;

        var sendCommandOpResult = await _dittoClient.PostCommandAsync(thingId, command, new { value = true }, timeout: 10);

        return sendCommandOpResult;
    }
}
