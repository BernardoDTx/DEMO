using DTx.Base.Common.Misc;
using DTx.Base.Domain.Common;
using Microsoft.Extensions.Options;
using R2U.IoT.ResourcesQueue.Constants;
using DTx.Base.Common.OperationResultBase;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using R2U.IoT.ResourcesQueue.Entities.Exceptions;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using R2U.IoT.ResourcesQueue.Entities.Services.QueueService.Interfaces;
using R2U.IoT.ResourcesQueue.Entities.Services.DittoServices.Interfaces;
using R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob.Interfaces;

namespace R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob;

public class ProcessUnresponsiveItemsJob
(
    IUnitOfWork unitOfWork,
    IQueueService queueService,
    IFetchDevicesService fetchDevicesService,
    ILogger<ProcessUnresponsiveItemsJob> logger,
    IDittoClient<DittoSuperAdminClient> dittoClient,
    IUnresponsiveItemManager unresponsiveItemManager,
    IOptions<ProcessUnresponsiveItemsJobConfig> deviceHealthyJobConfigOptions,
    IOptions<ProcessInconsistentItemsJobConfig> deviceInconsistentItemsJobConfigOptions
)
    : IProcessUnresponsiveItemsJob
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IQueueService _queueService = queueService;
    private readonly ILogger<ProcessUnresponsiveItemsJob> _logger = logger;
    private readonly IDittoClient<DittoSuperAdminClient> _dittoClient = dittoClient;
    private readonly IFetchDevicesService _fetchDevicesService = fetchDevicesService;
    private readonly IUnresponsiveItemManager _unresponsiveItemManager = unresponsiveItemManager;
    private readonly ProcessUnresponsiveItemsJobConfig _deviceUnresponsiveItemsJobConfig = deviceHealthyJobConfigOptions.Value;
    private readonly ProcessInconsistentItemsJobConfig _deviceInconsistentItemsJobConfig = deviceInconsistentItemsJobConfigOptions.Value;

    public async Task ProcessAsync()
    {
        var startJobTime = DateTime.UtcNow;
        string methodLocation = Location(nameof(ProcessAsync));
        int processingDelayInterval = TimeSpan.FromMinutes(_deviceUnresponsiveItemsJobConfig.DelayBetweenNodeAndDeviceProcessingInMinutes).Seconds;

        _logger.LogInformation($"{methodLocation}: Starting ProcessUnresponsiveItemsJob at {startJobTime}.");

        var newUnhealthyDeviceIds = await GetNewUnhealthyDeviceIdsAsync();

        await MarkDevicesAsUnhealthyAsync(startJobTime, newUnhealthyDeviceIds);

        await SleepAsync(processingDelayInterval);

        bool existsUnresponsiveNodes = await ProcessUnresponsiveDevicesAsync(ConstantStrings.NODE_DEVICE_TYPE);

        await SleepAsync(processingDelayInterval);

        bool existsUnresponsiveDevices = await ProcessUnresponsiveDevicesAsync(ConstantStrings.DEVICE_DEVICE_TYPE);

        if (!existsUnresponsiveNodes && !existsUnresponsiveDevices)
        {
            _logger.LogInformation($"{methodLocation}: No unresponsive devices found to process for {ConstantStrings.NODE_DEVICE_TYPE} and {ConstantStrings.DEVICE_DEVICE_TYPE}.");

            await _unresponsiveItemManager.CleanAllUnresponsiveItemsFromQueueAsync(_unitOfWork);

            return;
        }

        _unresponsiveItemManager.KeepProcessingUnresponsiveItems();

        _logger.LogInformation($"{methodLocation}: Processed unresponsive devices for {ConstantStrings.NODE_DEVICE_TYPE} and {ConstantStrings.DEVICE_DEVICE_TYPE}.");
    }

    private async Task MarkDevicesAsUnhealthyAsync(DateTime startJobTime, List<string> newUnhealthyDeviceIds)
    {
        if (newUnhealthyDeviceIds.None()) return;

        var sendUnhealthyTask = SendUnhealthyStatusToDevicesAsync(startJobTime, newUnhealthyDeviceIds);
        var updateStatusTask = UpdateQueueItemsStatusToFailedAsync(newUnhealthyDeviceIds);

        await Task.WhenAll(sendUnhealthyTask, updateStatusTask);
    }

    private async Task SendUnhealthyStatusToDevicesAsync(DateTime startJobTime, List<string> newUnhealthyDeviceIds)
    {
        var propertyValue = new
        {
            healthy = false,
            unhealthySince = GetUnixTimestampForDate(startJobTime)
        };

        foreach (var thingId in newUnhealthyDeviceIds)
        {
            var sendCommandOpResult = await _dittoClient.PatchThingPropertyAsync(thingId, ConstantStrings.HEALTH_CHECK_ATTRIBUTE_PATH, propertyValue);

            if (!sendCommandOpResult.IsSuccess)
            {
                string methodLocation = Location(nameof(MarkDevicesAsUnhealthyAsync));
                _logger.LogError(ErrorMessages.LogErrorTemplate, methodLocation,
                    ProcessUnresponsiveItemsJobErrors.FailedToSetUnhealthyDeviceProperties(thingId));

                continue;
            }

            await SleepAsync(_deviceUnresponsiveItemsJobConfig.TimeInSecondsToWaitBetweenRequestsToPreventThrottling);
        }
    }

    private async Task UpdateQueueItemsStatusToFailedAsync(List<string> newUnhealthyDeviceIds)
    {
        var updateQueueItemsOpResult = await _queueService.UpdateStatusFailedAsync([.. newUnhealthyDeviceIds.Select(id => Guid.TryParse(id, out var guid) ? guid : Guid.Empty)]);
    }

    private async Task<bool> ProcessUnresponsiveDevicesAsync(string deviceType)
    {
        string methodLocation = Location(nameof(ProcessUnresponsiveDevicesAsync));
        bool hasUnresponsiveDevices = false;

        await foreach (var opResult in _fetchDevicesService
            .ExecuteAsync(GenerateDeviceTypeSearchTerm(deviceType),
            _deviceUnresponsiveItemsJobConfig.MaxUnresponsiveDevicesPerIteration))
        {
            if (!opResult.IsSuccess)
            {
                _logger.LogError(ErrorMessages.LogErrorTemplate, methodLocation,
                    ProcessUnresponsiveItemsJobErrors.FailedToGetUnresponsiveDevices());

                throw new FetchDittoDevicesException($"{methodLocation}: Failed to fetch unresponsive devices from Ditto.");
            }

            if (opResult.Result!.Items.Count == 0)
            {
                _logger.LogInformation($"{methodLocation}: No unresponsive devices found to process for device type {deviceType}.");

                break;
            }

            hasUnresponsiveDevices = true;

            await SaveUnresponsiveItemAsync(opResult.Result!.Items, deviceType);
          
            await SleepAsync(_deviceUnresponsiveItemsJobConfig.DelayBetweenIterationInSeconds);
        }

        return hasUnresponsiveDevices;
    }

    private async Task SaveUnresponsiveItemAsync(List<DittoDevice> devices, string deviceType)
    {
        var saveUnresponsiveItemsOpResult = await _queueService.SaveUnresponsiveItemAsync(devices, deviceType);

        if (!saveUnresponsiveItemsOpResult.IsSuccess)
        {
            string methodLocation = Location(nameof(SaveUnresponsiveItemAsync));
            _logger.LogError(ErrorMessages.LogErrorTemplate, methodLocation,
                ProcessUnresponsiveItemsJobErrors.FailedToSaveUnresponsiveItems(devices.Select(d => d.ThingId).ToArray()));

            throw new FailToSaveUnresponsiveItemsException($"{methodLocation}: Failed to save unresponsive devices to the queue.");
        }
    }

    private string GenerateDeviceTypeSearchTerm(string deviceType)
    {
        long timestamp = GetUnixTimestampForDate(DateTime.UtcNow
            .AddHours(-_deviceUnresponsiveItemsJobConfig.AllowedInactivityTimeInHours));

        string unresponsiveDevicesQuery =
            $"filter=and(eq(attributes/protocol/deviceType,\"{deviceType}\")," +
            $"le(features/metrics/properties/connectionStatus/value/lastMetricAt/timestamp,{timestamp})," +
            $"ne(attributes/healthStatus/healthy,'false'))&fields=thingId";

        return unresponsiveDevicesQuery;
    }

    private async Task<List<string>> GetNewUnhealthyDeviceIdsAsync()
    {
        var getNewUnhealthyDeviceIdOpResult = await _queueService.GetInconsistentMaxRetriedProcessedAsync(
            _deviceUnresponsiveItemsJobConfig.MaxRecoveryAttemptsPerItem,
            _deviceInconsistentItemsJobConfig.MaxRecoveryAttemptsPerItem);

        if (!getNewUnhealthyDeviceIdOpResult.IsSuccess)
        {
            string methodLocation = Location(nameof(GetNewUnhealthyDeviceIdsAsync));

            _logger.LogError(ErrorMessages.LogErrorTemplate, methodLocation, "Failed to get new unhealthy device IDs.");

            throw new GetQueueItemsException($"{methodLocation}: Failed to get new unhealthy device IDs.");
        }

        return getNewUnhealthyDeviceIdOpResult.Result?.Select(guid => guid.ToString()).ToList() ?? new List<string>();
    }

    private static long GetUnixTimestampForDate(DateTime date)
        => new DateTimeOffset(date).ToUnixTimeMilliseconds();

    private static string Location(string method) => $"{nameof(ProcessUnresponsiveItemsJob)}.{method}";

    private static async Task SleepAsync(int seconds) => await Task.Delay(seconds * 1000);
}
