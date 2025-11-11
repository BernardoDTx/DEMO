using DTx.Base.Common.ErrorHandler;
using Microsoft.Extensions.Logging;
using DTx.Base.Common.OperationResultBase;
using R2UT.IoT.Ingestor.Entities.Services.SendRebirthsServices.Interfaces;
using R2UT.IoT.Ingestor.Configs;
using Microsoft.Extensions.Options;

namespace R2UT.IoT.Ingestor.Entities.Services.SendRebirthsServices;

public class SendRebirthsService
(
    ILogger<SendRebirthsService> logger,
    IHttpClientFactory httpClientFactory,
    IOptions<ResourcesQueueEndpoints> resourcesQueueEndpoints
)
    : ISendRebirthsService
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    private readonly ILogger<SendRebirthsService> _logger = logger;
    private readonly ResourcesQueueEndpoints _resourcesQueueEndpoints = resourcesQueueEndpoints.Value;

    public async Task<IVoidOperationResult> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var operationResult = new VoidOperationResult();

        var location = $"{nameof(SendRebirthsService)}.{nameof(ExecuteAsync)}";

        try
        {
            _logger.LogInformation($"{location}: Sending rebirth messages...");

            var client = _httpClientFactory.CreateClient(HttpClientExtensions.ResourcesQueueHttpClient);
            var response = await client.PostAsync(_resourcesQueueEndpoints.SendNodeRebirths, null, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync(cancellationToken);

                _logger.LogError($"{location}: Failed to send rebirth messages. Status Code: {response.StatusCode}, Error: {errorMessage}");

                return operationResult.AddError(Error.Failure(location, $"Status Code: {response.StatusCode}, Error: {errorMessage}"));
            }

            _logger.LogInformation($"{location}: Rebirth messages sent successfully.");

            return operationResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{location}: An error occurred while sending rebirth messages.");

            return operationResult.AddError(Error.Failure(location, ex.Message));
        }
    }
}
