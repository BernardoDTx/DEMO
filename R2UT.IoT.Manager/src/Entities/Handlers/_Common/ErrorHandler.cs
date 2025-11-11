using System.Net;
using Microsoft.Extensions.Options;
using R2UT.IoT.Manager.Constants;
using R2UT.IoT.Manager.Entities.Events;
using R2UT.IoT.Manager.Middlewares.Helpers;

namespace R2UT.IoT.Manager.Entities.Handlers.Common;

public class ErrorHandler
(
    NotifyEventHandler<dynamic> notifyEvent,
    ILogger<NotifyThirdPartyHandler> logger,
    IHttpContextAccessor httpContextAccessor,
    IOptions<List<WebhookSettings>> webhookSettings
) 
    : NotifyThirdPartyHandler(notifyEvent, logger, httpContextAccessor, webhookSettings)
{
    private const string _location = $"{nameof(ErrorHandler)}.{nameof(SendAsync)}";

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        try
        {
            var response = await base.SendAsync(request, token);

            NotifyThirdPartyIfNecessary(response, new
            {
                UserId = _httpContextAccessor.HttpContext!.GetUserId()
            });

            if (response.IsSuccessStatusCode || response.Content.Headers.ContentLength > 0)
                return response;

            return Error(HttpStatusCode.BadRequest, BadRequestMessage);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{_location}: {ex.Message}");

            return InternalServerError();
        }
    }
}
