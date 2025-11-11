using DTx.Base.Common.LoggingExtensions;
using DTx.Base.Domain.Common;
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2U.IoT.ResourcesQueue.Entities.Data.Enums;
using R2U.IoT.ResourcesQueue.Jobs.ListenHealthyItemsJob.Interfaces;
using R2U.IoT.ResourcesQueue.Jobs.ProcessRebirthsJob.Interfaces;
using R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob.Interfaces;

namespace R2U.IoT.ResourcesQueue.Jobs.Common;

public class ResourcesQueueAgent : IUnresponsiveItemTracker, IUnresponsiveItemManager, INodeRebirthMonitor
{
    private static readonly Lazy<ResourcesQueueAgent> _instance =
        new Lazy<ResourcesQueueAgent>(() =>
        new ResourcesQueueAgent(), LazyThreadSafetyMode.ExecutionAndPublication);

    public static ResourcesQueueAgent Instance => _instance.Value;

    private bool _thereAreUnresponsiveItemsToProcess;
    private readonly ILogger<ResourcesQueueAgent> _logger;
    private DateTime _lastRebirthDateTime = DateTime.MinValue;

    private ResourcesQueueAgent()
    {
        _thereAreUnresponsiveItemsToProcess = true;
        _logger = LoggerProvider.GetLogger<ResourcesQueueAgent>();
    }

    public async Task<int> CleanAllUnresponsiveItemsFromQueueAsync(IUnitOfWork unitOfWork)
    {
        var cleanOpResult = await unitOfWork.ExecuteDeleteWhereAsync<QueueItem>(x => x.Action == Actions.DeviceUnresponsive && x.ItemStatus != ItemStatus.Failed);

        if (cleanOpResult.HasErrors)
        {
            _logger.LogError($"{Location(nameof(CleanAllUnresponsiveItemsFromQueueAsync))}: Failed to clean unresponsive items from the queue.");

            return 0;
        }

        _logger.LogInformation($"{Location(nameof(CleanAllUnresponsiveItemsFromQueueAsync))}: Cleaned {cleanOpResult.Result} unresponsive items from the queue.");

        _thereAreUnresponsiveItemsToProcess = false;

        return cleanOpResult.Result;
    }

    public bool ExistUnresponsiveItemsToProcess()
    {
        if (!_thereAreUnresponsiveItemsToProcess)
        {
            _logger.LogInformation($"{Location(nameof(ExistUnresponsiveItemsToProcess))}: No unresponsive items to process.");

            return _thereAreUnresponsiveItemsToProcess;
        }

        _logger.LogInformation($"{Location(nameof(ExistUnresponsiveItemsToProcess))}: There are unresponsive items to process.");

        return _thereAreUnresponsiveItemsToProcess;
    }

    public void KeepProcessingUnresponsiveItems()
    {
        _logger.LogInformation($"{Location(nameof(KeepProcessingUnresponsiveItems))}: Keeping processing unresponsive items.");

        _thereAreUnresponsiveItemsToProcess = true;
    }

    private static string Location(string methodName)
    {
        return $"{nameof(ResourcesQueueAgent)}.{methodName}";
    }

    public void RefreshLastNodeRebirthsDateTime()
    {
        _lastRebirthDateTime = DateTime.UtcNow;
    }

    public DateTime GetLastNodeRebirthsDateTime()
    {
        return _lastRebirthDateTime;
    }
}