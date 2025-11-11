using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using R2UT.IoT.Ingestor.Entities.Services.SendRebirthsServices.Interfaces;
using R2UT.IoT.Ingestor.Entities.SparkplugApp.Subscribers.Interfaces;
using R2UT.SparkplugNet.Core.Interfaces;

namespace R2UT.IoT.Ingestor.Entities.Processors;

internal class ClearStorageAndSendRebirthsOnStartup
(
    ILogger<ClearStorageAndSendRebirthsOnStartup> logger,
    IKnownDeviceMetricsDatabase database,
    ISparkplugEventListener sparkplugEventListener,
    ISendRebirthsService sendRebirthsService
)
    : IHostedService
{
    private readonly ILogger<ClearStorageAndSendRebirthsOnStartup> _logger = logger;
    private readonly IKnownDeviceMetricsDatabase _database = database;
    private readonly ISparkplugEventListener _sparkplugEventListener = sparkplugEventListener;
    private readonly ISendRebirthsService sendRebirthsService = sendRebirthsService;
    private const string _location = $"{nameof(ClearStorageAndSendRebirthsOnStartup)}.{nameof(StartAsync)}";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation($"{_location}: Cleaning Cache before starting application...");

        var clearOpResult = await _database.ClearStorageAsync();

        if (clearOpResult.HasErrors)
        {
            _logger.LogError($"{_location}: Failed to clear the storage: {string.Join("\n", clearOpResult.Errors.Select(x => x.PublicDescription))}");

            throw new FailedToClearStorageException("Failed to clear the storage.");
        }

        _logger.LogInformation($"{_location}: Storage cleared successfully.");

        var opResult = await sendRebirthsService.ExecuteAsync(cancellationToken);

        if (opResult.HasErrors)
        {
            _logger.LogError($"{_location}: Failed to send rebirths: {string.Join("\n", opResult.Errors.Select(x => x.PublicDescription))}");
        }
        else
        {
            _logger.LogInformation($"{_location}: Rebirths sent successfully.");
        }

        await _sparkplugEventListener.StartListeningAsync();
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stopping application...");
    }
}

public class FailedToClearStorageException : Exception
{
    public FailedToClearStorageException(string message) : base(message) { }
}
