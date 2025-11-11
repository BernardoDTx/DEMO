using System.Net;
using System.Net.ServerSentEvents;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using R2UT.IoT.Manager.Entities.Common;

namespace R2UT.IoT.Manager.Entities.Handlers;

public class RealTimeUpdatesHandler
(
    ILogger<SingleCommandHandler> logger,
    IHttpContextAccessor httpContextAccessor
)
    : BaseHandler
(
    logger,
    httpContextAccessor
)
{
    private readonly JsonSerializerOptions jsonSerializerOptionsForRead = new()
    {
        PropertyNameCaseInsensitive = true
    };
    private readonly JsonSerializerOptions jsonSerializerOptionsForWrite = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken _)
    {
        SetSseResponseHeaders();
        var response = _httpContextAccessor.HttpContext!.Response;
        var cancelationToken = CancellationToken.None;

        try
        {
            SetRequestUriWithQuery(request);

            await using var stream = await CreateSseHttpClient()
                .GetStreamAsync(request.RequestUri, cancelationToken);

            await foreach (var sseEvent in SseParser.Create(stream).EnumerateAsync(cancelationToken))
            {
                (bool flowControl, string? rawMetricsJson) = TryExtractMetricsEvent(sseEvent.Data);

                if (!flowControl) continue;

                await WriteSseEventAsync(response, rawMetricsJson, cancelationToken);
            }
        }
        catch (OperationCanceledException e)
        {
            _logger.LogWarning(e, "Real-time updates stream was canceled by the client.");

            return Ok("Request Canceled by the client.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while handling real-time updates.");

            return Error(HttpStatusCode.InternalServerError, "General error: {Message}", ex.Message);
        }

        return Ok("Real-time updates stream closed.");
    }

    private void SetRequestUriWithQuery(HttpRequestMessage request)
    {
        var baseUri = request.RequestUri?.GetLeftPart(UriPartial.Path);
        string ids = GetPlaceholdersFromContext(ThingIdKey);
        string query = string.Format(SSEQueryParameter, ids);

        request.RequestUri = new Uri(baseUri + query);
    }

    private static async Task WriteSseEventAsync(HttpResponse response, string? rawMetricsJson, CancellationToken cancelationToken)
    {
        var sseMessage = $"data: {rawMetricsJson}\n\n";

        var sseBytes = Encoding.UTF8.GetBytes(sseMessage);
        await response.Body.WriteAsync(sseBytes, cancelationToken);
        await response.Body.FlushAsync(cancelationToken);
    }

    private HttpClient CreateSseHttpClient()
        => GetRequiredService<IHttpClientFactory>()
        .CreateClient(HttpClients.SSEClient);

    private (bool flowControl, string? value) TryExtractMetricsEvent(string jsonMessage)
    {
        try
        {
            if (!jsonMessage.StartsWith("{", StringComparison.InvariantCultureIgnoreCase))
                return (flowControl: true, value: KeepAliveMessage);

            var doc = JsonDocument.Parse(jsonMessage);
            var context = doc.RootElement.GetProperty(ContextPropertyName);

            string topicType = null;


            string? topic = context.GetProperty(TopicKey).GetString();
            string? thingId = doc.RootElement.GetProperty(ThingIdKey).GetString();

            if (topic!.EndsWith(MergeTopicIdentification, StringComparison.InvariantCultureIgnoreCase))
            {
                topicType = DataUpdateEventType;
            }
            else if (topic!.EndsWith(ModifiedTopicIdentification, StringComparison.InvariantCultureIgnoreCase))
            {
                topicType = DataBirthEventType;
            }

            if (string.IsNullOrEmpty(topicType) || string.IsNullOrEmpty(thingId))
                return (flowControl: false, value: null);

            string? path = context.GetProperty(PathKey).GetString();
            if (!MetricsPathKey.Equals(path, StringComparison.InvariantCultureIgnoreCase))
                return (flowControl: false, value: null);

            var propertiesElement = context
                .GetProperty(ValueKey)
                .GetProperty(PropertiesKey);

            string rawMetricsJson = GetMetricsJsonFromDocument(propertiesElement.GetRawText(), thingId, topicType);

            return (flowControl: true, value: rawMetricsJson);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to extract metrics event from JSON message: {Message}", ex.Message);

            return (flowControl: false, value: null);
        }
    }

    private string GetMetricsJsonFromDocument(string data, string? thingId, string topicType)
    {
        var deviceProperties = JsonSerializer.Deserialize<Dictionary<string, DittoFeatureProperty>>(data, jsonSerializerOptionsForRead);

        var metrics = deviceProperties?
            .Where(kvp => kvp.Value != null
                && !kvp.Key.Equals(DeviceControlMetricName, StringComparison.InvariantCultureIgnoreCase))
            .Select(kvp => new DeviceMetric(
                kvp.Value.Name,
                kvp.Value.Value,
                kvp.Value.ValueType,
                kvp.Value.Timestamp,
                kvp.Value.Alias
            ))
            .ToList() ?? [];

        int metricsCount = metrics.Count;
        if (metrics == null || metricsCount == 0) return string.Empty;

        if (metricsCount == 1 && topicType.Equals(DataBirthEventType, StringComparison.InvariantCultureIgnoreCase))
        {
            topicType = DataDeathEventType;
        }

        var payload = new
        {
            thingId,
            eventType = topicType,
            metrics
        };

        var rawMetricsJson = JsonSerializer.Serialize(payload, jsonSerializerOptionsForWrite);

        return rawMetricsJson;
    }

    private void SetSseResponseHeaders()
    {
        _httpContextAccessor.HttpContext!.Response.Headers.TryAdd("Content-Type", "text/event-stream");
        _httpContextAccessor.HttpContext!.Response.Headers.TryAdd("Cache-Control", "no-cache");
        _httpContextAccessor.HttpContext!.Response.Headers.TryAdd("Connection", "keep-alive");
    }

    private record DeviceMetric(string? Name, object? Value, string? ValueType, long? Timestamp, int? Alias);
}
