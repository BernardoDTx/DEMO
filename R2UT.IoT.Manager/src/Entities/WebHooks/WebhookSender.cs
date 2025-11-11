using System.Text;
using Newtonsoft.Json;
using R2UT.IoT.Manager.Entities.Common;
using R2UT.IoT.Manager.Entities.WebHooks.Interfaces;

namespace R2UT.IoT.Manager.Entities.WebHooks;

public class WebhookSender
(
    IHttpClientFactory httpClientFactory,
    ILogger<WebhookSender> logger
)
    : IWebhookSender
{
    private readonly ILogger<WebhookSender> _logger = logger;
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    private const string _location = $"{nameof(WebhookSender)}.{nameof(SendWebhookAsync)}";

    public async Task SendWebhookAsync<TWebHookData>(Uri abosulteUri, string method, TWebHookData? data = null) where TWebHookData : class
    {
        try
        {
            if (!abosulteUri.IsAbsoluteUri) return;

            var client = _httpClientFactory.CreateClient(HttpClients.WebhookSender);

            StringContent content = BuildRequestContent(abosulteUri, data);

            switch (method)
            {
                case "POST":
                    _ = await client.PostAsync(abosulteUri, content);
                    break;
                case "PATCH":
                    _ = await client.PatchAsync(abosulteUri, content);
                    break;
                default:
                    _logger.LogError($"{_location}: Webhook method {method} is not valid.");
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{_location}: Error sending webhook. {ex.Message}.");
        }
    }

    private StringContent BuildRequestContent<TWebhookData>(Uri abosulteUri, TWebhookData? data) where TWebhookData : class
    {
        if (data == null)
        {
            _logger.LogWarning($"{_location}: Webhook data is null.");
            return new StringContent(string.Empty);
        }

        var json = JsonConvert.SerializeObject((TWebhookData?)data);

        _logger.LogInformation($"{_location}: Sending webhook to {abosulteUri}");
        _logger.LogDebug($"{_location}: Sending webhook with body {json}");

        var content = new StringContent(json, Encoding.UTF8, JsonContentTypeKey);

        return content;
    }
}