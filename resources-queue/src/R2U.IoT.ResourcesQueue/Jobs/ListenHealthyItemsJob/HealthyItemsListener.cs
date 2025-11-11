using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using R2U.IoT.ResourcesQueue.Configs;
using R2U.IoT.ResourcesQueue.Constants;
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2U.IoT.ResourcesQueue.Entities.Data.Enums;
using R2U.IoT.ResourcesQueue.Jobs.ListenHealthyItemsJob.Interfaces;
using System.Net.ServerSentEvents;
using System.Text.Json;

namespace R2U.IoT.ResourcesQueue.Jobs.ListenHealthyItemsJob;

public class HealthyItemsListener
(
    ILogger<HealthyItemsListener> logger,
    IHttpClientFactory httpClientFactory,
    IUnresponsiveItemTracker unresponsiveItemTracker,
    IOptions<DittoServiceSettings> dittoServiceOptions,
    IDbContextFactory<ResourcesQueueDbContext> dbContextFactory
)
    : BackgroundService
{
    private const int RestartDelaySeconds = 2;
    private const string AcceptHeaderName = "Accept";
    private const string HealthyPropertyName = "healthy";
    private const string ThingIdPropertyName = "thingId";
    private const string SseMediaType = "text/event-stream";
    private const string AttributesPropertyName = "attributes";
    private const string HealthStatusPropertyName = "healthStatus";
    private const string HealthyThingsQuery = "/things?filter=eq(attributes/healthStatus/healthy,'true')";

    private readonly ILogger<HealthyItemsListener> _logger = logger;
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    private readonly DittoServiceSettings _dittoServiceSettings = dittoServiceOptions.Value;
    private readonly IUnresponsiveItemTracker _unresponsiveItemTracker = unresponsiveItemTracker;
    private readonly IDbContextFactory<ResourcesQueueDbContext> _dbContextFactory = dbContextFactory;

    protected override async Task ExecuteAsync(CancellationToken _)
    {
        var cancelationToken = CancellationToken.None;
        string location = Location(nameof(ExecuteAsync));

        try
        {
            await using var stream = await CreateSseHttpClient()
                .GetStreamAsync(_dittoServiceSettings.EndpointsPrefix + HealthyThingsQuery, cancelationToken);

            await foreach (var sseEvent in SseParser.Create(stream).EnumerateAsync(cancelationToken))
            {
                (bool isHealthy, string? thingId) = TryGetHealthyThingId(sseEvent.Data);

                if (!isHealthy) continue;

                if(!_unresponsiveItemTracker.ExistUnresponsiveItemsToProcess())
                {
                    _logger.LogInformation($"{location}: All unresponsive items have been processed. No need to handle healthy items.");

                    continue;
                }

                await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancelationToken);

                await RemoveUnresponsiveItemFromQueueAsync(dbContext, thingId);
            }
        }
        catch (OperationCanceledException e)
        {
            _logger.LogWarning(e, $"{location}: Real - time updates stream was canceled by the client.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{location}: An error occurred while handling real-time updates.");
        }
        finally
        {
            _logger.LogInformation($"{location}: HealthyItemsListener has stopped. And will be restarted in a few seconds.");

            await Task.Delay(TimeSpan.FromSeconds(RestartDelaySeconds), cancelationToken);

            await ExecuteAsync(cancelationToken);
        }
    }

    private async Task RemoveUnresponsiveItemFromQueueAsync(ResourcesQueueDbContext dbContext, string? thingId)
    {
        int rowsAffected = await dbContext.Queue
            .Where(q => q.ThingId == thingId && q.Action == Actions.DeviceHealthy)
            .ExecuteDeleteAsync();

        var location = Location(nameof(RemoveUnresponsiveItemFromQueueAsync));

        if (rowsAffected > 0)
            _logger.LogInformation($"{location}: Removed unresponsive item from the queue for ThingId: {thingId}.");
        else
            _logger.LogInformation($"{location}: No unresponsive items found in the queue for ThingId: {thingId}.");
    }

    private (bool isHealthy, string? thingId) TryGetHealthyThingId(string jsonMessage)
    {
        try
        {
            if (!jsonMessage.StartsWith("{", StringComparison.InvariantCultureIgnoreCase))
                return (isHealthy: false, thingId: null);

            var doc = JsonDocument.Parse(jsonMessage);
            var isHealthy = doc.RootElement
                .GetProperty(AttributesPropertyName)
                .GetProperty(HealthStatusPropertyName)
                .GetProperty(HealthyPropertyName)
                .GetBoolean();

            string? thingId = doc.RootElement
                .GetProperty(ThingIdPropertyName)
                .GetString();

            if (!isHealthy || string.IsNullOrEmpty(thingId))
                return (isHealthy: false, thingId: null);

            return (isHealthy, thingId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{Location(nameof(TryGetHealthyThingId))}: Failed to extract metrics event from JSON message: {ex.Message}");

            return (isHealthy: false, thingId: null);
        }
    }

    private HttpClient CreateSseHttpClient()
    {
        var client = _httpClientFactory
            .CreateClient(HttpClients.SSEClient);

        client.DefaultRequestHeaders
            .Add(AcceptHeaderName, SseMediaType);

        return client;
    }

    private string Location(string methodName) => $"{nameof(HealthyItemsListener)}.{methodName}";
}
