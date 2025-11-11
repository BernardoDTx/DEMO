using R2UT.IoT.Manager.Entities.Events;
using R2UT.IoT.Manager.Constants;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;

namespace R2UT.IoT.Manager.Entities.Handlers.Common;

public abstract class NotifyThirdPartyHandler
(
    NotifyEventHandler<dynamic> notifyEvent,
    ILogger<NotifyThirdPartyHandler> logger,
    IHttpContextAccessor httpContextAccessor,
    IOptions<List<WebhookSettings>> webhookSettings
)
    : BaseHandler
(
    logger,
    httpContextAccessor
)
{
    protected readonly NotifyEventHandler<dynamic> _notifyEvent = notifyEvent;
    protected readonly IOptions<List<WebhookSettings>> _webhookSettings = webhookSettings;
    public readonly Dictionary<WebhookSettings, string> _regexPatterns = webhookSettings.Value
        .ToDictionary(x => x, x => BuildRegexPattern(x.From));

    protected void NotifyThirdPartyIfNecessary<TWebHookData>
    (
        HttpResponseMessage response,
        TWebHookData? data = null
    )
        where TWebHookData : class
    {
        PathString requestPath = _httpContextAccessor.HttpContext!.Request.Path;
        string httpMethod = _httpContextAccessor.HttpContext.Request.Method;

        Task.Run(() => ProcessWebhookEvents(response, requestPath, httpMethod, data));
    }

    private void ProcessWebhookEvents<TWebHookData>
    (
        HttpResponseMessage response,
        PathString requestPath,
        string httpMethod,
        TWebHookData? data = null
    )
        where TWebHookData : class
    {
        if (!response.IsSuccessStatusCode || httpMethod.Equals(HttpMethod.Get.ToString(), StringComparison.OrdinalIgnoreCase))
            return;

        var routes = MatchWebhookRoute(_regexPatterns, requestPath, httpMethod);
        var replacedToRoutes = GetReplacedToRoutes(_regexPatterns, requestPath);

        foreach (var route in routes)
        {
            _notifyEvent.Invoke(this,
            new NotifyEventArgs<dynamic>
            {
                Uri = new Uri(replacedToRoutes[route.To]),
                Method = route.ToMethod,
                EndpointContext = new EndpointContext<dynamic>(requestPath, httpMethod, (int)response.StatusCode, data)
            });
        }
    }

    public static Dictionary<string, string> GetReplacedToRoutes(Dictionary<WebhookSettings, string> _regexPatterns, string path)
    {
        Dictionary<string, string> toRouteWithReplacedPlaceholders = [];

        foreach (var item in _regexPatterns)
        {
            var match = Regex.Match(path, item.Value, RegexOptions.IgnoreCase);

            if (match.Success)
            {
                var groups = match.Groups
                    .Cast<Group>()
                    .Skip(1)
                    .Select(g => g.Value)
                    .ToList();

                if (groups.Count == 0) return toRouteWithReplacedPlaceholders;

                toRouteWithReplacedPlaceholders[item.Key.To] = string.Format(item.Key.To, [.. groups]);
            }
        }

        return toRouteWithReplacedPlaceholders;
    }

    private static List<WebhookSettings> MatchWebhookRoute(Dictionary<WebhookSettings, string> regexPatterns, string path, string httpMethod)
       => regexPatterns
           .Where(x =>
               MatchUriWithPlaceholders(x.Value, path)
               && x.Key.FromMethod == httpMethod)
           .Select(x => x.Key)
           .ToList();

    private static string BuildRegexPattern(string uriPattern)
    {
        var regexPattern = Regex.Escape(uriPattern)
                .Replace("{Guid}", "([0-9a-fA-F-]{36})")
                .Replace("{string}", "(.*)")
                .Replace("\\", "")
                .Replace("{int}", "(\\d+)");

        regexPattern = "^" + regexPattern + "$";

        return regexPattern;
    }

    private static bool MatchUriWithPlaceholders(string regexPattern, string path) =>
        Regex.Match(path, regexPattern, RegexOptions.IgnoreCase).Success;
}
