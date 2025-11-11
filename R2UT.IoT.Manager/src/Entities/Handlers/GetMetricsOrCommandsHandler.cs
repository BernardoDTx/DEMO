using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using R2UT.IoT.Manager.Entities.Common;

namespace R2UT.IoT.Manager.Entities.Handlers;

public class GetMetricsOrCommandsHandler
(
    ILogger<GetMetricsOrCommandsHandler> logger,
    IHttpContextAccessor httpContextAccessor
)
    : BaseHandler
(
    logger,
    httpContextAccessor
)
{
    private const string ActionsInfoEndpointPath = "/actions/info";
    private const string ActionsInfoKey = "ActionsInfo";

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        var path = request.RequestUri.GetLeftPart(UriPartial.Path);
        request.RequestUri = new Uri(path + MetricsFields);

        var response = await base.SendAsync(request, token);

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadFromJsonAsync<DittoDevice>(token);

            if (content == null)
                return InternalServerError();

            string? requestPath = _httpContextAccessor.HttpContext.Request.Path.Value;

            Func<DittoFeatureProperty, bool> filterCommandsOrMetrics = requestPath
                .EndsWith(MetricsEndpointPathKey, StringComparison.CurrentCultureIgnoreCase)
                ? x => true
                : x => x.IsCommand ?? false;

            List<ThingMetric> metrics = content?.Features?.Metrics?.Properties?.Values
                .Where(filterCommandsOrMetrics)
                .Select(x => new ThingMetric
                (
                    Name: x.Name,
                    MetricId: x.Alias?.ToString(),
                    DataType: x.ValueType,
                    Value: x.Value,
                    IsCommand: x.IsCommand ?? false,
                    ExtendedProps: x.ExtendedProps
                ))
                .ToList() ?? [];

            if(metrics.Any() && requestPath.EndsWith(ActionsInfoEndpointPath, StringComparison.CurrentCultureIgnoreCase))
            {
                _httpContextAccessor.HttpContext.Items[ActionsInfoKey] = metrics;

                return Ok<List<ThingMetric>>([]);
            }

            return Ok(metrics);
        }

        return await HandleDittoErrorResponseAsync(response, token);
    }
}