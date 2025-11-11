using DTx.Base.Common.ErrorHandler;
using Microsoft.Extensions.Options;
using R2U.IoT.ResourcesQueue.Constants;
using R2U.IoT.ResourcesQueue.Jobs.ProcessRebirthsJob.Interfaces;
using R2U.IoT.ResourcesQueue.Entities.Services.QueueService.Interfaces;
using R2U.IoT.ResourcesQueue.Entities.Services.DittoServices.Interfaces;
using R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob.Interfaces;

namespace R2U.IoT.ResourcesQueue.Jobs.ProcessRebirthsJob;

public class EnqueueRebirthsJob
(
    ILogger<EnqueueRebirthsJob> logger,
    INodeRebirthMonitor nodeRebirthMonitor,
    IServiceScopeFactory serviceScopeFactory,
    IUnresponsiveItemManager unresponsiveItemManager,
    IOptions<EnqueueRebirthsJobConfiguration> configOptions
)
    : IHostedService
{
    private readonly ILogger<EnqueueRebirthsJob> _logger = logger;
    private readonly INodeRebirthMonitor _nodeRebirthMonitor = nodeRebirthMonitor;
    private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;
    private readonly EnqueueRebirthsJobConfiguration _configOptions = configOptions.Value;
    private readonly IUnresponsiveItemManager _unresponsiveItemManager = unresponsiveItemManager;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        string location = $"{nameof(EnqueueRebirthsJob)}.{nameof(StartAsync)}";

        _logger.LogInformation($"{location}: The Job {_configOptions.Name} is starting...");

        if (_configOptions.Enabled)
        {
            if (IsNotTimeForNextRebirthRun())
            {
                _logger.LogInformation($"{location}: Rebirth interval has not elapsed since the last run. Skipping execution.");

                return;
            }

            _nodeRebirthMonitor.RefreshLastNodeRebirthsDateTime(); //call this first will prevent other instances to run concurrently

            await EnqueueDeviceNodesAsync(retryCount: 0, cancellationToken);

            return;
        }

        _logger.LogInformation($"{location}: The Job {_configOptions.Name} is disabled. Skipping execution.");
    }

    private bool IsNotTimeForNextRebirthRun()
    {
        var lastRebirthDateTime = _nodeRebirthMonitor.GetLastNodeRebirthsDateTime();
        var timeSinceLastRebirth = DateTime.UtcNow - lastRebirthDateTime;

        return timeSinceLastRebirth < TimeSpan.FromHours(_configOptions.TimeInHoursBetweenConsecutiveRuns);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        string location = $"{nameof(EnqueueRebirthsJob)}.{nameof(StopAsync)}";

        _logger.LogInformation($"{location}: Application stopping.");
    }

    private async Task EnqueueDeviceNodesAsync(int retryCount, CancellationToken cancellationToken)
    {
        string location = $"{nameof(EnqueueRebirthsJob)}.{nameof(EnqueueDeviceNodesAsync)}";
        var searchTerm =
            $"filter=and(eq(attributes/protocol/deviceType,\"{ConstantStrings.NODE_DEVICE_TYPE}\")," +
            $"ne(attributes/healthStatus/healthy,'false'))&fields=thingId";

        try
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var queueService = scope.ServiceProvider.GetRequiredService<IQueueService>();
            var fetchDevicesService = scope.ServiceProvider.GetRequiredService<IFetchDevicesService>();

            await foreach (var result in fetchDevicesService.ExecuteAsync(searchTerm, _configOptions.MaxItemsPerIteration))
            {
                if (result.HasErrors)
                {
                    _logger.LogError($"{location}: Error fetching device nodes from Ditto: {FormatErrors(result.Errors)}");

                    continue;
                }

                if (result.Result!.Items!.Count == 0)
                {
                    _logger.LogInformation($"{location}: No device nodes found to process.");

                    break;
                }

                _unresponsiveItemManager.KeepProcessingUnresponsiveItems();

                var saveDevicesResult = await queueService.SaveUnresponsiveItemAsync(result.Result!.Items, ConstantStrings.NODE_DEVICE_TYPE);

                if (saveDevicesResult.HasErrors)
                {
                    _logger.LogError($"{location}: Error saving unresponsive device nodes to the queue: {FormatErrors(saveDevicesResult.Errors)}");

                    continue;
                }

                _logger.LogInformation($"{location}: Processed {result.Result.Items.Count} device nodes.");

                await Task.Delay(TimeSpan.FromSeconds(_configOptions.DelayBetweenIterationsInSeconds), cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{location}: Error processing unresponsive items during startup");

            if (retryCount++ == _configOptions.MaxRetries)
            {
                _logger.LogCritical($"{location}: Max retries reached. Stopping the job.");

                return;
            }

            _logger.LogInformation($"{location}: Retrying to enqueue rebirth messages for all device nodes in {_configOptions.DelayBetweenRetriesInSeconds} seconds. Retry attempt {retryCount} of {_configOptions.MaxRetries}.");

            await Task.Delay(TimeSpan.FromSeconds(_configOptions.DelayBetweenRetriesInSeconds), cancellationToken);

            await EnqueueDeviceNodesAsync(retryCount, cancellationToken);
        }

        _logger.LogInformation($"{location}: Finished to enqueue rebirth messages for all device nodes.");
    }

    private static string FormatErrors(List<Error> errors)
    {
        return string.Join(", ", errors.Select(e => e.PublicDescription));
    }
}
