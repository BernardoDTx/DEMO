using System.Text;
using DTx.Base.Common.OperationResultBase;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using DTxError = DTx.Base.Common.ErrorHandler.Error;
using Microsoft.AspNetCore.Mvc;
using DAE.IoT.InfluxDB.Client.Common;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Org;
using DAE.IoT.InfluxDB.Client.Entities.InfluxTaskEntity.Params;

namespace DAE.IoT.InfluxDB.Client.Entities.InfluxTaskEntity.Service;

public class InfluxTaskService
(
    ILogger<InfluxTaskService> logger,
    IHttpClientFactory factory
)
    : IInfluxTaskService
{
    private readonly ILogger<InfluxTaskService> _logger = logger;
    private readonly IHttpClientFactory _httpClientFactory = factory;

    public async Task<IVoidOperationResult> PublishTaskAsync(PublishTaskParams publishParams)
    {
        HttpClient httpClient = _httpClientFactory.CreateClient("InfluxDBClient");
        var opResult = new VoidOperationResult();
        
        try
        {
            var uri = InfluxTaskServiceUris.PublishTaskUri();

            string json = JsonSerializer.Serialize(publishParams);

            var response = await httpClient.PostAsync(uri, new StringContent(json, Encoding.UTF8, "application/json"));

            if(!response.IsSuccessStatusCode)
            {
                var description = await response.Content.ReadAsStringAsync();
                var probDetails = new ProblemDetails
                {
                    Title = description,
                    Status = 400
                };

                var error = ErrorConverter.ConvertJsonToError(probDetails!, $"{nameof(InfluxTaskService)}.{nameof(PublishTaskAsync)}");

                if (error != default)
                {
                    return opResult.AddError(error);
                }
            }
        }
        catch (Exception ex)
        {
            opResult.AddError(DTx.Base.Common.ErrorHandler.Error.Failure($"{nameof(InfluxTaskService)}.{nameof(PublishTaskAsync)}", $"Error trying to create InfluxDB task. {ex.Message}"));
        }

        return opResult;
    }

    public async Task<IOperationResult<string>> GetOrgIDAsync(string orgName)
    {
        HttpClient httpClient = _httpClientFactory.CreateClient("InfluxDBClient");
        IOperationResult<string> opResult = new OperationResult<string>();

        try
        {
            var uri = InfluxTaskServiceUris.GetOrgIDUri();

            var response = await httpClient.GetAsync(uri);

            if (!response.IsSuccessStatusCode)
            {
                var description = await response.Content.ReadAsStringAsync();
                var probDetails = new ProblemDetails
                {
                    Title = description,
                    Status = 400
                };

                var error = ErrorConverter.ConvertJsonToError(probDetails!, $"{nameof(InfluxTaskService)}.{nameof(GetOrgIDAsync)}");

                if (error != default)
                {
                    return opResult.AddError(error);
                }
            }

            string json = await response.Content.ReadAsStringAsync();
            var orgID = SearchForCorrectOrgId(json, orgName);

            if (string.IsNullOrEmpty(orgID))
            {
                _logger.LogWarning($"{nameof(InfluxTaskService)}.{nameof(GetOrgIDAsync)}: No Org ID found for the name '{orgName}'.");

                return opResult.AddError(DTxError.NotFound($"{nameof(GetOrgIDAsync)}", $"No Org ID found for the name '{orgName}'."));
            }

            opResult.SetValue(orgID);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(InfluxTaskService)}.{nameof(GetOrgIDAsync)}: Error trying to retrieve InfluxDB Org ID. {ex.Message}");

            opResult.AddError(DTxError.Failure($"{nameof(GetOrgIDAsync)}", $"Error trying to retrieve InfluxDB Org ID.", ex.Message));
        }

        return opResult;
    }

    private string SearchForCorrectOrgId(string json, string orgName)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        OrgResponse orgsResponse = JsonSerializer.Deserialize<OrgResponse>(json, options);

        foreach (var org in orgsResponse?.Orgs ?? [])
        {
            if (string.Equals(org.Name, orgName, StringComparison.OrdinalIgnoreCase))
            {
                return org.Id;
            }
        }

        return string.Empty;
    }
}