using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DAE.IoT.Manager.Client.Entities.Common;
using DAE.IoT.Manager.Client.Helpers;
using DTx.Base.Common.ErrorHandler;
using DTx.Base.Common.OperationResultBase;
using Microsoft.Extensions.Logging;

namespace DAE.IoT.Manager.Client.Entities.DittoRouter;

public class DittoRouterClient<THttpClient>
(
    IHttpClientFactory factory,
    ILogger<DittoRouterClient<THttpClient>> logger,
    IoTManagerEndpointPrefix<THttpClient> managerEndpointPrefix
) : IDittoRouterClient<THttpClient>
{
    IHttpClientFactory _httpClientFactory = factory;
    private readonly ILogger<DittoRouterClient<THttpClient>> _logger = logger;
    private readonly IoTManagerEndpointPrefix<THttpClient> _managerEndpointPrefix = managerEndpointPrefix;

    public async Task<IVoidOperationResult> SendCommandByThingIdAsync(string tenantId, SingleCommandRequestBody singleCommandRequestBody, string thingId)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new VoidOperationResult();

        try
        {
            var uri = DittoRouterClientUris.ThingCommandsByIdUri(_managerEndpointPrefix.Prefix, tenantId, thingId);

            var response = await httpClient.PostAsJsonAsync(uri, singleCommandRequestBody);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(SendCommandByThingIdAsync)}: Error trying to send command to thing {thingId} in tenant {tenantId}. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            _logger.LogInformation($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(SendCommandByThingIdAsync)}: Command sent to thing {thingId} in tenant {tenantId}.");

            return opResult;
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(SendCommandByThingIdAsync)}: Error trying to send command to thing {thingId} in tenant {tenantId}. {ex.Message}");

            return opResult.AddError(Error.Failure($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(SendCommandByThingIdAsync)}", $"Error trying to create command. {ex.Message}"));
        }
    }

    public async Task<IVoidOperationResult> SendCommandsAsync(string tenantId, CommandRequestList commandRequestBody)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new VoidOperationResult();

        try
        {
            var uri = DittoRouterClientUris.CommandsUri(_managerEndpointPrefix.Prefix, tenantId);

            var response = await httpClient.PostAsJsonAsync(uri, commandRequestBody);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(SendCommandsAsync)}: Error trying to send commands to tenant {tenantId}. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            _logger.LogInformation($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(SendCommandsAsync)}: Sent {commandRequestBody.Commands.Count} commands to tenant {tenantId}.");

            return opResult;
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(SendCommandsAsync)}: Error trying to send commands to tenant {tenantId}. {ex.Message}");

            return opResult.AddError(Error.Failure($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(SendCommandsAsync)}", $"Error trying to create command. {ex.Message}"));
        }
    }

    public async Task<IVoidOperationResult> SendCommandsBulkAsync(string tenantId, BulkCommandRequestBody bulkCommandRequestBody)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new VoidOperationResult();

        try
        {
            var uri = DittoRouterClientUris.CommandsBulkUri(_managerEndpointPrefix.Prefix, tenantId);

            var response = await httpClient.PostAsJsonAsync(uri, bulkCommandRequestBody);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(SendCommandsBulkAsync)}: Error trying to send commands to devices with {bulkCommandRequestBody.PropPath} equal to {bulkCommandRequestBody.PropValue} in tenant {tenantId}. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            _logger.LogInformation($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(SendCommandsBulkAsync)}: Sent commands to devices with {bulkCommandRequestBody.PropPath} equal to {bulkCommandRequestBody.PropValue} in tenant {tenantId}.");

            return opResult;
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(SendCommandsBulkAsync)}: Error trying to send commands to tenant {tenantId}. {ex.Message}");

            return opResult.AddError(Error.Failure($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(SendCommandsBulkAsync)}", $"Error trying to create command. {ex.Message}"));
        }
    }

    public async Task<IOperationResult<List<ThingCommand>>> GetThingCommandsByIdAsync(string tenantId, string thingId)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new OperationResult<List<ThingCommand>>();

        try
        {
            string uri = DittoRouterClientUris.ThingCommandsByIdUri(_managerEndpointPrefix.Prefix, tenantId, thingId);
            var response = await httpClient.GetAsync(uri);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingCommandsByIdAsync)}: Error trying to get thing commands. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            _logger.LogInformation($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingCommandsByIdAsync)}: Got {response.Content.Headers.ContentLength} bytes of commands for thing {thingId} in tenant {tenantId}.");

            return opResult.SetValue(await response.Content.ReadFromJsonAsync<List<ThingCommand>>());
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingCommandsByIdAsync)}: Error trying to get thing commands. {ex.Message}");

            return opResult.AddError(Error.Failure(
                $"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingCommandsByIdAsync)}",
                $"Error trying to get thing commands. {ex.Message}"
            ));
        }
    }

    public async Task<IOperationResult<List<ThingCommand>>> GetThingMetricsByIdAsync(string tenantId, string thingId)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new OperationResult<List<ThingCommand>>();

        try
        {
            string uri = DittoRouterClientUris.ThingMetricsByIdUri(_managerEndpointPrefix.Prefix, tenantId, thingId);
            var response = await httpClient.GetAsync(uri);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingMetricsByIdAsync)}: Error trying to get thing metrics. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            _logger.LogInformation($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingMetricsByIdAsync)}: Got {response.Content.Headers.ContentLength} bytes of metrics for thing {thingId} in tenant {tenantId}.");

            return opResult.SetValue(await response.Content.ReadFromJsonAsync<List<ThingCommand>>());
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingMetricsByIdAsync)}: Error trying to get thing metrics. {ex.Message}");

            return opResult.AddError(Error.Failure(
                $"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingMetricsByIdAsync)}",
                $"Error trying to get thing metrics. {ex.Message}"
            ));
        }
    }

    public async Task<IOperationResult<DittoDevice>> GetThingByIdAsync(string tenantId, string thingId)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new OperationResult<DittoDevice>();

        try
        {
            var uri = DittoRouterClientUris.ThingByIdUri(_managerEndpointPrefix.Prefix, tenantId, thingId);

            var response = await httpClient.GetAsync(uri);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingByIdAsync)}: Error trying to get thing. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            _logger.LogInformation($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingByIdAsync)}: Got {response.Content.Headers.ContentLength} bytes of thing {thingId} in tenant {tenantId}.");

            return opResult.SetValue(await response.Content.ReadFromJsonAsync<DittoDevice>());
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingByIdAsync)}: Error trying to get thing. {ex.Message}");

            return opResult.AddError(Error.Failure($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingByIdAsync)}", $"Error trying to get a thing. {ex.Message}"));
        }
    }

    public async Task<IOperationResult<DittoAttributeProperty>> GetThingAttributesByIdAsync(string tenantId, string thingId)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new OperationResult<DittoAttributeProperty>();

        try
        {
            var uri = DittoRouterClientUris.ThingAttributesByIdUri(_managerEndpointPrefix.Prefix, tenantId, thingId);

            var response = await httpClient.GetAsync(uri);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingAttributesByIdAsync)}: Error trying to get thing attributes. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            var content = await response.Content.ReadFromJsonAsync<DittoAttributeProperty>();

            if (content == null)
            {
                _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingAttributesByIdAsync)}: Error trying to get thing attributes. Content is null.");
             
                return opResult.AddError(Error.Failure($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingAttributesByIdAsync)}", $"Error trying to get thing attributes. Content is null."));
            }

            _logger.LogInformation($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingAttributesByIdAsync)}: Got {response.Content.Headers.ContentLength} bytes of attributes for thing {thingId} in tenant {tenantId}.");

            return opResult.SetValue(content);
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingAttributesByIdAsync)}: Error trying to get thing attributes. {ex.Message}");

            return opResult.AddError(Error.Failure($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingAttributesByIdAsync)}", $"Error trying to get thing attributes. {ex.Message}"));
        }
    }

    public async Task<IOperationResult<Dictionary<string, DittoFeature>>> GetThingFeaturesByIdAsync(string tenantId, string thingId)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new OperationResult<Dictionary<string, DittoFeature>>();

        try
        {
            var uri = DittoRouterClientUris.ThingFeaturesByIdUri(_managerEndpointPrefix.Prefix, tenantId, thingId);

            var response = await httpClient.GetAsync(uri);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingFeaturesByIdAsync)}: Error trying to get thing features. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            _logger.LogInformation($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingFeaturesByIdAsync)}: Got {response.Content.Headers.ContentLength} bytes of features for thing {thingId} in tenant {tenantId}.");

            return opResult.SetValue(await response.Content.ReadFromJsonAsync<Dictionary<string, DittoFeature>>());
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingFeaturesByIdAsync)}: Error trying to get thing features. {ex.Message}");

            return opResult.AddError(Error.Failure($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingFeaturesByIdAsync)}", $"Error trying to get thing features. {ex.Message}"));
        }
    }

    public async Task<IOperationResult<object>> GetThingByIdWithPathAsync(string tenantId, string thingId, string path)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new OperationResult<object>();

        try
        {
            var uri = DittoRouterClientUris.ThingByIdwithPathUri(_managerEndpointPrefix.Prefix, tenantId, thingId, path);

            var response = await httpClient.GetAsync(uri);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingByIdWithPathAsync)}: Error trying to get thing with path. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            _logger.LogInformation($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingByIdWithPathAsync)}: Got {response.Content.Headers.ContentLength} bytes of thing with path {path} for thing {thingId} in tenant {tenantId}.");

            return opResult.SetValue(await response.Content.ReadFromJsonAsync<object>());
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingByIdWithPathAsync)}: Error trying to get thing with path. {ex.Message}");

            return opResult.AddError(Error.Failure($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingByIdWithPathAsync)}", $"Error trying to get thing with path. {ex.Message}"));
        }
    }

    public async Task<IOperationResult<List<DittoDevice>>> GetThingsSearchAsync(string tenantId, string searchParams)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new OperationResult<List<DittoDevice>>();
        try
        {
            var uri = DittoRouterClientUris.ThingsSearchUri(_managerEndpointPrefix.Prefix, tenantId, searchParams);
            var response = await httpClient.GetAsync(uri);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingsSearchAsync)}: Error trying to search ditto things. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            SearchThingResult<DittoDevice>? searchThingResult = await response.Content.ReadFromJsonAsync<SearchThingResult<DittoDevice>>();
            if (searchThingResult == null || searchThingResult.Items == null)
            {
                _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingsSearchAsync)}: Error trying to search ditto things. Content is null.");

                return opResult.AddError(Error.Failure($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingsSearchAsync)}", $"Error trying to search ditto things."));
            }

            _logger.LogInformation($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingsSearchAsync)}: Got {response.Content.Headers.ContentLength} bytes of things for tenant {tenantId}.");

            return opResult.SetValue(searchThingResult.Items);
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingsSearchAsync)}: Error trying to search ditto things. {ex.Message}");

            return opResult.AddError(Error.Failure($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingsSearchAsync)}", $"Error trying to search ditto things. {ex.Message}"));
        }
    }

    public async Task<IOperationResult<List<DittoDevice>>> GetThingsSearchCountAsync(string tenantId, string searchParams)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new OperationResult<List<DittoDevice>>();
        try
        {
            var uri = DittoRouterClientUris.ThingsSearchCountUri(_managerEndpointPrefix.Prefix, tenantId, searchParams);
            var response = await httpClient.GetAsync(uri);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingsSearchCountAsync)}: Error trying to search ditto things. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            _logger.LogInformation($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingsSearchCountAsync)}: Got {response.Content.Headers.ContentLength} bytes of things for tenant {tenantId}.");

            return opResult.SetValue(await response.Content.ReadFromJsonAsync<List<DittoDevice>>());
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingsSearchCountAsync)}: Error trying to search ditto things. {ex.Message}");

            return opResult.AddError(Error.Failure($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(GetThingsSearchCountAsync)}", $"Error trying to search ditto things. {ex.Message}"));
        }
    }

    public async Task<IVoidOperationResult> CreateThingByIdAsync(string tenantId, DittoDevice device)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new VoidOperationResult();

        try
        {
            var uri = DittoRouterClientUris.ThingByIdUri(_managerEndpointPrefix.Prefix, tenantId, device.ThingId);

            var response = await httpClient.PutAsJsonAsync(uri, device);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(CreateThingByIdAsync)}: Error trying to create thing. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            _logger.LogInformation($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(CreateThingByIdAsync)}: Created thing {device.ThingId} in tenant {tenantId}.");

            return opResult;
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(CreateThingByIdAsync)}: Error trying to create thing. {ex.Message}");

            return opResult.AddError(Error.Failure($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(CreateThingByIdAsync)}", $"Error trying to add a device thing. {ex.Message}"));
        }
    }

    public async Task<IVoidOperationResult> DeleteThingByIdAsync(string tenantId, string thingId)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new VoidOperationResult();

        try
        {
            var uri = DittoRouterClientUris.ThingByIdUri(_managerEndpointPrefix.Prefix, tenantId, thingId);

            var response = await httpClient.DeleteAsync(uri);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(DeleteThingByIdAsync)}: Error trying to delete thing. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            _logger.LogInformation($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(DeleteThingByIdAsync)}: Deleted thing {thingId} in tenant {tenantId}.");

            return opResult;
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(DeleteThingByIdAsync)}: Error trying to delete thing. {ex.Message}");

            return opResult.AddError(Error.Failure($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(DeleteThingByIdAsync)}", $"Error trying to delete thing. {ex.Message}"));
        }
    }

    public async Task<IVoidOperationResult> UpdateThingByIdAsync(string tenantId, string thingId, string path, object value)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new VoidOperationResult();

        try
        {
            var uri = DittoRouterClientUris.ThingByIdwithPathUri(_managerEndpointPrefix.Prefix, tenantId, thingId, path);

            var response = await httpClient.PatchAsync(uri, new StringContent(JsonSerializer.Serialize(value), Encoding.UTF8, "application/merge-patch+json"));

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(UpdateThingByIdAsync)}: Error trying to update thing. {response.StatusCode} - {response.ReasonPhrase}");

                await HelperFunctionsManager.GetDetailError(opResult, response);

                return opResult;
            }

            _logger.LogInformation($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(UpdateThingByIdAsync)}: Updated thing {thingId} in tenant {tenantId}.");

            return opResult;
        }
        catch (Exception ex)
        {
            _logger.LogError($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(UpdateThingByIdAsync)}: Error trying to update thing. {ex.Message}");

            return opResult.AddError(Error.Failure($"{nameof(DittoRouterClient<THttpClient>)}.{nameof(UpdateThingByIdAsync)}", $"Error trying to update a device thing. {ex.Message}"));
        }
    }

    private HttpClient GetHttpClient()
    {
        return _httpClientFactory.CreateClient(typeof(THttpClient).Name);
    }
}