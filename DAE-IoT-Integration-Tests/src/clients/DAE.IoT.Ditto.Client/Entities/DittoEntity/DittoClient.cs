using System.Net.Http.Headers;
using System.Net.Http.Json;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DAE.IoT.Ditto.Client.Helpers;
using DTx.Base.Common.ErrorHandler;
using DTx.Base.Common.OperationResultBase;
using Microsoft.Extensions.Logging;

namespace DAE.IoT.Ditto.Client.Entities.DittoEntity;

public class DittoClient<THttpClient>
(
    IHttpClientFactory factory,
    ILogger<DittoClient<THttpClient>> logger,
    DittoEndpointPrefix<THttpClient> dittoEndpoints
)
    : IDittoClient<THttpClient>
{
    private const string MergePatchMediaType = "application/merge-patch+json";
    private const string ContentTypeHeader = "Content-Type";

    IHttpClientFactory _httpClientFactory = factory;
    private readonly ILogger<DittoClient<THttpClient>> _logger = logger;
    private readonly DittoEndpointPrefix<THttpClient> _dittoEndpoints = dittoEndpoints;

    public async Task<IVoidOperationResult> DeleteThingByIdAsync(string thingId)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new VoidOperationResult();

        try
        {
            var response = await httpClient.DeleteAsync(DittoClientUris.ThingByIdUri(_dittoEndpoints.Prefix, thingId));

            if (!response.IsSuccessStatusCode)
            {
                var error = await HelperFunctions.GetErrorAsync(response);

                return opResult.AddError(error);
            }

            return opResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(DittoClient<THttpClient>)}.{nameof(DeleteThingByIdAsync)}: Error trying to delete thing with id {thingId}.");

            return opResult.AddError(Error.Failure($"{nameof(DittoClient<THttpClient>)}.{nameof(DeleteThingByIdAsync)}", $"Error trying to delete thing.", ex.Message));
        }
    }

    public async Task<IVoidOperationResult> PutThingAsync(DittoDevice dittoDevice)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new VoidOperationResult();

        try
        {
            var response = await httpClient.PutAsJsonAsync(DittoClientUris.ThingByIdUri(_dittoEndpoints.Prefix, dittoDevice.ThingId), dittoDevice);

            if (!response.IsSuccessStatusCode)
            {
                var error = await HelperFunctions.GetErrorAsync(response);

                return opResult.AddError(error);
            }

            return opResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(DittoClient<THttpClient>)}.{nameof(PutThingAsync)}: Error trying to put thing with id {dittoDevice.ThingId}.");

            return opResult.AddError(Error.Failure($"{nameof(DittoClient<THttpClient>)}.{nameof(PutThingAsync)}", $"Error trying to put thing.", ex.Message));
        }
    }

    public async Task<IVoidOperationResult> PostCommandAsync(string thingId, string commandAlias, object commandData, int timeout = 5)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new VoidOperationResult();

        try
        {
            var response = await httpClient.PostAsJsonAsync(DittoClientUris.CommandUri(_dittoEndpoints.Prefix, thingId, commandAlias, timeout), commandData);

            if (!response.IsSuccessStatusCode)
            {
                var error = await HelperFunctions.GetErrorAsync(response);

                return opResult.AddError(error);
            }

            return opResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(DittoClient<THttpClient>)}.{nameof(PostCommandAsync)}: Error trying to post command {commandAlias} to thing with id {thingId}.");

            return opResult.AddError(Error.Failure($"{nameof(DittoClient<THttpClient>)}.{nameof(PostCommandAsync)}", $"Error trying to post command.", ex.Message));
        }
    }

    public async Task<IVoidOperationResult> PatchThingPropertyAsync(string thingId, string propertyPath, object propertyValue)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new VoidOperationResult();

        try
        {
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(MergePatchMediaType));

            var request = new HttpRequestMessage(HttpMethod.Patch, DittoClientUris.PatchThingPropertyUri(_dittoEndpoints.Prefix, thingId, propertyPath))
            {
                Content = JsonContent.Create(propertyValue, new MediaTypeHeaderValue(MergePatchMediaType))
            };

            var response = await httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await HelperFunctions.GetErrorAsync(response);
                return opResult.AddError(error);
            }

            return opResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(DittoClient<THttpClient>)}.{nameof(PatchThingPropertyAsync)}: Error trying to patch property {propertyPath} to thing with id {thingId}.");
            return opResult.AddError(Error.Failure($"{nameof(DittoClient<THttpClient>)}.{nameof(PatchThingPropertyAsync)}", $"Error trying to patch property.", ex.Message));
        }
    }

    public async Task<IOperationResult<DittoDevice>> GetThingByIdAsync(string thingId)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new OperationResult<DittoDevice>();

        try
        {
            var response = await httpClient.GetAsync(DittoClientUris.ThingByIdUri(_dittoEndpoints.Prefix, thingId));

            if (!response.IsSuccessStatusCode)
            {
                var error = await HelperFunctions.GetErrorAsync(response);

                return opResult.AddError(error);
            }

            return opResult.SetValue(await response.Content.ReadFromJsonAsync<DittoDevice>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(DittoClient<THttpClient>)}.{nameof(GetThingByIdAsync)}: Error trying to get thing with id {thingId}.");

            return opResult.AddError(Error.Failure($"{nameof(DittoClient<THttpClient>)}.{nameof(GetThingByIdAsync)}", $"Error trying to get a thing.", ex.Message));
        }
    }

    public async Task<IOperationResult<List<DittoDevice>>> GetThingsSearchAsync(string searchParams)
    {
        var opResult = new OperationResult<List<DittoDevice>>();
        var searchResult = await GetThingsSearchAsync<DittoDevice>(searchParams);

        if (searchResult.HasErrors)
        {
            return opResult.AddErrorsFrom(searchResult);
        }

        return opResult.SetValue(searchResult.Result!.Items);
    }

    public async Task<IOperationResult<SearchThingResult<TDittoThing>>> GetThingsSearchAsync<TDittoThing>(string searchParams)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new OperationResult<SearchThingResult<TDittoThing>>();

        try
        {
            var response = await httpClient.GetAsync(DittoClientUris.ThingsSearchUri(_dittoEndpoints.Prefix, searchParams));

            if (!response.IsSuccessStatusCode)
            {
                var error = await HelperFunctions.GetErrorAsync(response);

                return opResult.AddError(error);
            }

            var result = await response.Content.ReadFromJsonAsync<SearchThingResult<TDittoThing>>();

            return opResult.SetValue(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(DittoClient<THttpClient>)}.{nameof(GetThingsSearchAsync)}: Error trying to search things with params {searchParams}.");

            return opResult.AddError(Error.Failure($"{nameof(DittoClient<THttpClient>)}.{nameof(GetThingsSearchAsync)}", $"Error trying to search ditto things.", ex.Message));
        }
    }

    public async Task<IOperationResult<DittoPolicy>> GetPolicyByIdAsync(string policyId)
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new OperationResult<DittoPolicy>();

        try
        {
            var response = await httpClient.GetAsync(DittoClientUris.PolicyByIdUri(_dittoEndpoints.Prefix, policyId));

            if (!response.IsSuccessStatusCode)
            {
                var error = await HelperFunctions.GetErrorAsync(response);

                return opResult.AddError(error);
            }

            return opResult.SetValue(await response.Content.ReadFromJsonAsync<DittoPolicy>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(DittoClient<THttpClient>)}.{nameof(GetPolicyByIdAsync)}: Error trying to get policy with id {policyId}.");

            return opResult.AddError(Error.Failure($"{nameof(DittoClient<THttpClient>)}.{nameof(GetPolicyByIdAsync)}", $"Error trying to get ditto policy.", ex.Message));
        }
    }

    public async Task<IOperationResult<List<string>>> GetConnectionsAsync()
    {
        HttpClient httpClient = GetHttpClient();
        var opResult = new OperationResult<List<string>>();

        try
        {
            var response = await httpClient.GetAsync(DittoClientUris.ConnectionsUri(_dittoEndpoints.Prefix));

            if (!response.IsSuccessStatusCode)
            {
                var error = await HelperFunctions.GetErrorAsync(response);

                return opResult.AddError(error);
            }

            return opResult.SetValue(await response.Content.ReadFromJsonAsync<List<string>>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(DittoClient<THttpClient>)}.{nameof(GetConnectionsAsync)}: Error trying to get connections.");

            return opResult.AddError(Error.Failure($"{nameof(DittoClient<THttpClient>)}.{nameof(GetConnectionsAsync)}", $"Error trying to get connections.", ex.Message));
        }
    }

    private HttpClient GetHttpClient()
    {
        return _httpClientFactory.CreateClient(typeof(THttpClient).Name);
    }
}