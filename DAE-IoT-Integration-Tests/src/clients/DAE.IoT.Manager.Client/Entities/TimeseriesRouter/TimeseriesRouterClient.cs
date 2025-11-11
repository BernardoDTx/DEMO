using System.Text.Json;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Results;
using DAE.IoT.Manager.Client.Entities.Common;
using DAE.IoT.Manager.Client.Helpers;
using DTx.Base.Common.ErrorHandler;
using DTx.Base.Common.OperationResultBase;
using Microsoft.Extensions.Logging;

namespace DAE.IoT.Manager.Client.Entities.TimeseriesRouter;

public class TimeseriesRouterClient<THttpClient>
(
    IHttpClientFactory factory,
    ILogger<TimeseriesRouterClient<THttpClient>> logger,
    IoTManagerEndpointPrefix<THttpClient> managerEndpointPrefix
) : ITimeseriesRouterClient<THttpClient>
{
    IHttpClientFactory _httpClientFactory = factory;
    private readonly ILogger<TimeseriesRouterClient<THttpClient>> _logger = logger;
    private readonly IoTManagerEndpointPrefix<THttpClient> _managerEndpointPrefix = managerEndpointPrefix;
    private readonly JsonSerializerOptions jsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<IOperationResult<InfluxAggregatedResult>> GetAgregationByAssetGroupAsync
    (
        string tenantId,
        string assetGroup,
        Dictionary<string, string> queryParamsList
    )
    {
        var opResult = new OperationResult<InfluxAggregatedResult>();
        HttpClient httpClient = GetHttpClient();

        try
        {
            var uri = TimeseriesRouterClientUris.AggregationByAssetGroupUri(_managerEndpointPrefix.Prefix, tenantId, assetGroup, queryParamsList);

            var response = await httpClient.GetAsync(uri);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(TimeseriesRouterClient<THttpClient>)}.{nameof(GetAgregationByAssetGroupAsync)}: Error trying to get aggregated data for {assetGroup}. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            var content = await response.Content.ReadAsStringAsync();
            var influxAggregatedResult = JsonSerializer.Deserialize<InfluxAggregatedResult>(content, jsonSerializerOptions);

            _logger.LogInformation($"{nameof(TimeseriesRouterClient<THttpClient>)}.{nameof(GetAgregationByAssetGroupAsync)}: Successfully retrieved aggregated data for {assetGroup}.");

            return opResult.SetValue(influxAggregatedResult);
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(TimeseriesRouterClient<THttpClient>)}.{nameof(GetAgregationByAssetGroupAsync)}: Error trying to get aggregated data for {assetGroup}. {ex.Message}");

            return opResult.AddError(Error.Failure($"{nameof(TimeseriesRouterClient<THttpClient>)}.{nameof(GetAgregationByAssetGroupAsync)}", $"Error trying to get aggregated data. {ex.Message}"));
        }
    }

    public async Task<IOperationResult<InfluxHistoryResult>> GetHistoryByThingIdAsync
    (
        string tenantId,
        string thingId,
        Dictionary<string, string> queryParamsList
    )
    {
        var opResult = new OperationResult<InfluxHistoryResult>();
        HttpClient httpClient = GetHttpClient();

        try
        {
            var uri = TimeseriesRouterClientUris.HistoryByThingIdUri(_managerEndpointPrefix.Prefix, tenantId, thingId, queryParamsList);

            var response = await httpClient.GetAsync(uri);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(TimeseriesRouterClient<THttpClient>)}.{nameof(GetHistoryByThingIdAsync)}: Error trying to get data. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            var content = await response.Content.ReadAsStringAsync();
            var influxHistoryResult = JsonSerializer.Deserialize<InfluxHistoryResult>(content, jsonSerializerOptions);

            _logger.LogInformation($"{nameof(TimeseriesRouterClient<THttpClient>)}.{nameof(GetHistoryByThingIdAsync)}: Successfully retrieved data.");

            return opResult.SetValue(influxHistoryResult);
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(TimeseriesRouterClient<THttpClient>)}.{nameof(GetHistoryByThingIdAsync)}: Error trying to get data. {ex.Message}");

            return opResult.AddError(Error.Failure($"{nameof(TimeseriesRouterClient<THttpClient>)}.{nameof(GetHistoryByThingIdAsync)}", $"Error trying to get data. {ex.Message}"));
        }
    }

    private HttpClient GetHttpClient()
    {
        return _httpClientFactory.CreateClient(typeof(THttpClient).Name);
    }

    public async Task<IOperationResult<List<AggregatedMetricResult>>> GetAgregationByThingIdAsync(string tenantId, string thingId, Dictionary<string, string> queryParamsList)
    {
        var opResult = new OperationResult<List<AggregatedMetricResult>>();
        HttpClient httpClient = GetHttpClient();

        try
        {
            var uri = TimeseriesRouterClientUris.AggregationByThingIdUri(_managerEndpointPrefix.Prefix, tenantId, thingId, queryParamsList);

            var response = await httpClient.GetAsync(uri);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(TimeseriesRouterClient<THttpClient>)}.{nameof(GetAgregationByThingIdAsync)}: Error trying to get data. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            var content = await response.Content.ReadAsStringAsync();
            var aggregatedMetricResults = JsonSerializer.Deserialize<List<AggregatedMetricResult>>(content, jsonSerializerOptions);

            _logger.LogInformation($"{nameof(TimeseriesRouterClient<THttpClient>)}.{nameof(GetAgregationByThingIdAsync)}: Successfully retrieved data.");

            return opResult.SetValue(aggregatedMetricResults);
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(TimeseriesRouterClient<THttpClient>)}.{nameof(GetAgregationByThingIdAsync)}: Error trying to get data. {ex.Message}");

            return opResult.AddError(Error.Failure($"{nameof(TimeseriesRouterClient<THttpClient>)}.{nameof(GetAgregationByThingIdAsync)}", $"Error trying to get data. {ex.Message}"));
        }
    }
}
