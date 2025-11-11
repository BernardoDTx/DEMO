using System.Net.Http.Json;
using DAE.IoT.Simulator.Client.Common;
using DTx.Base.Common.ErrorHandler;
using DTx.Base.Common.OperationResultBase;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using DAE.IoT.Simulator.Client.Entities.SimulatorEntity.Results;

namespace DAE.IoT.Simulator.Client.Entities.SimulatorEntity;

public class SimulatorClient<THttpClient>(IHttpClientFactory factory) : ISimulatorClient<THttpClient>
{
    IHttpClientFactory _httpClientFactory = factory;

    public async Task<IOperationResult<List<LastMetricResult>>> GetLastMetricsByDeviceAsync(string device)
    {
        HttpClient httpClient =  _httpClientFactory.CreateClient(typeof(THttpClient).Name);
        var opResult = new OperationResult<List<LastMetricResult>>();

        try{
            var uri = SimulatorClientUris.GetLastMetricsByDeviceUri(device);

            var response = await httpClient.GetAsync(uri);

            if(!response.IsSuccessStatusCode)
            {
                var description = await response.Content.ReadAsStringAsync();
                var probDetails = new ProblemDetails
                {
                    Title = description,
                    Status = 400
                };

                Error error = ErrorConverter.ConvertJsonToError(probDetails!, $"{nameof(SimulatorClient<THttpClient>)}.{nameof(GetLastMetricsByDeviceAsync)}");

                if (error != default)
                {
                    return opResult.AddError(error);
                }

                return opResult;
            }

            var content = await response.Content.ReadAsStringAsync();
            var jsonList = GetJsonDocumentList(content);

            opResult.SetValue(jsonList!.Select(GetLastMetricResult).ToList());
        }
        catch (Exception ex)
        {
            opResult.AddError(Error.Failure($"{nameof(SimulatorClient<THttpClient>)}.{nameof(GetLastMetricsByDeviceAsync)}", $"Error trying to get last device metrics. {ex.Message}"));
        }

        return opResult;
    }

    public async Task<IVoidOperationResult> SimulateDeviceDataAsync(string device, Dictionary<string, object> metrics)
    {
        HttpClient httpClient =  _httpClientFactory.CreateClient(typeof(THttpClient).Name);
        var opResult = new VoidOperationResult();

        try
        {
            var uri = SimulatorClientUris.SendDDATAUri(device);

            var response = await httpClient.PostAsJsonAsync(uri, metrics);

            if (!response.IsSuccessStatusCode) 
            {
                var description = await response.Content.ReadAsStringAsync();
                var probDetails = new ProblemDetails
                {
                    Title = description,
                    Status = 400
                };

                Error error = ErrorConverter.ConvertJsonToError(probDetails!, $"{nameof(SimulatorClient<THttpClient>)}.{nameof(SimulateDeviceDataAsync)}");

                if (error != default)
                {
                    return opResult.AddError(error);
                }

                return opResult;
            }
        }
        catch(Exception ex)
        {
            opResult.AddError(Error.Failure($"{nameof(SimulatorClient<THttpClient>)}.{nameof(SimulateDeviceDataAsync)}", $"Error trying to simulate device. {ex.Message}"));
        }

        return opResult;
    }
    
     public async Task<IVoidOperationResult> SimulateDeviceDeathAsync(string device)
    {
        HttpClient httpClient = _httpClientFactory.CreateClient(typeof(THttpClient).Name);
        var opResult = new VoidOperationResult();

        try
        {
            var uri = SimulatorClientUris.SendDDEATHUri(device);

            var response = await httpClient.GetAsync(uri);

            if (!response.IsSuccessStatusCode)
            {
                var description = await response.Content.ReadAsStringAsync();
                var probDetails = new ProblemDetails
                {
                    Title = description,
                    Status = 400
                };

                Error error = ErrorConverter.ConvertJsonToError(probDetails!, $"{nameof(SimulatorClient<THttpClient>)}.{nameof(SimulateDeviceDeathAsync)}");

                if (error != default)
                {
                    return opResult.AddError(error);
                }

                return opResult;
            }
        }
        catch (Exception ex)
        {
            opResult.AddError(Error.Failure($"{nameof(SimulatorClient<THttpClient>)}.{nameof(SimulateDeviceDeathAsync)}", $"Error trying to simulate device DDeath. {ex.Message}"));
        }

        return opResult;
    }
    public async Task<IVoidOperationResult> SimulateDeviceRandomDataAsync(string device)
    {
        HttpClient httpClient = _httpClientFactory.CreateClient(typeof(THttpClient).Name);
        var opResult = new VoidOperationResult();

        try
        {
            var uri = SimulatorClientUris.SendDDATAUri(device);

            var response = await httpClient.GetAsync(uri);

            if (!response.IsSuccessStatusCode)
            {
                var description = await response.Content.ReadAsStringAsync();
                var probDetails = new ProblemDetails
                {
                    Title = description,
                    Status = 400
                };

                Error error = ErrorConverter.ConvertJsonToError(probDetails!, $"{nameof(SimulatorClient<THttpClient>)}.{nameof(SimulateDeviceRandomDataAsync)}");

                if (error != default)
                {
                    return opResult.AddError(error);
                }

                return opResult;
            }
        }
        catch (Exception ex)
        {
            opResult.AddError(Error.Failure($"{nameof(SimulatorClient<THttpClient>)}.{nameof(SimulateDeviceRandomDataAsync)}", $"Error trying to simulate device. {ex.Message}"));
        }

        return opResult;
    }

    public static List<JsonDocument> GetJsonDocumentList(string content)
    {
        JsonDocument json = JsonDocument.Parse(content);

        var array = json.RootElement.EnumerateArray();

        List<JsonDocument> jsonDocuments = new List<JsonDocument>();

        foreach (var item in array)
        {
            jsonDocuments.Add(JsonDocument.Parse(item.GetRawText()));
        }

        return jsonDocuments;
    }

    private LastMetricResult GetLastMetricResult(JsonDocument json)
    {
        return new LastMetricResult(
            Metric: json.RootElement.GetProperty("Metric").ToString()!,
            Timestamp: json.RootElement.GetProperty("Timestamp").GetDateTime()!,
            Value: json.RootElement.GetProperty("Value").ToString()
        );
    }
}
