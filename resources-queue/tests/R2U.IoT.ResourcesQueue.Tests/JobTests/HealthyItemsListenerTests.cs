using DAE.Authentication.Client.Resource;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DTx.Base.Common.OperationResultBase;
using DTx.Base.Domain.Common;
using R2U.IoT.ResourcesQueue.Constants;
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2U.IoT.ResourcesQueue.Entities.Data.Enums;
using R2U.IoT.ResourcesQueue.Tests.Entities;
using R2U.IoT.ResourcesQueue.Tests.Entities.Common.Interfaces;
using R2U.IoT.ResourcesQueue.Tests.Entities.Constants;
using R2U.IoT.ResourcesQueue.Tests.Entities.Resources;
using Xunit.Abstractions;

namespace R2U.IoT.ResourcesQueue.Tests.JobTests;

[CollectionDefinition(WebApiCollection.CollectionName, DisableParallelization = true)]
[Collection(WebApiCollection.CollectionName)]
public class HealthyItemsListenerJobTests
(
    IUnitOfWork unitofWork,
    IResourceManager<KCTestHelperBase> resourceClient,
    IHttpClientFactory httpClientFactory,
    IHealthyItemsListenerJob healthyItemsListener,
    IDittoClient<DittoSuperAdminClient> dittoClient,
    ITestOutputHelper testOutputHelper
)
    : ApiCall(
        unitofWork,
        resourceClient,
        httpClientFactory)
{
    private readonly IHealthyItemsListenerJob _healthyItemsListener = healthyItemsListener;
    private readonly IDittoClient<DittoSuperAdminClient> _dittoClient = dittoClient;
    private readonly ITestOutputHelper _testOutputHelper = testOutputHelper;

    [Fact]
    public async Task HealthyItemsListener_ShouldRemoveQueueItem_WhenDeviceRespondsToRebirth()
    {
        var dittoDevice = Device.SimulatorDeviceTest;
        CancellationTokenSource? cts = null;

        try
        {
            // Arrange
            await Setup_DittoDevice_Async(dittoDevice);

            await InsertHealthyQueueItemAsync(dittoDevice);

            // Act
            cts = new CancellationTokenSource();

            var executeTask = _healthyItemsListener.ExecuteAsync(cts.Token);

            var timeoutAndRebirthTask = TimeoutWithRebirthAsync(dittoDevice, cts.Token);

            await Task.WhenAny(executeTask, timeoutAndRebirthTask);

            // Assert
            await Task.Delay(Delay.rebirthProcessingDelay);

            var queueItem = await GetWhereAsync<QueueItem>(x => x.ThingId == dittoDevice && x.Action == Actions.DeviceHealthy);
            Assert.Empty(queueItem);
        }
        finally
        {
            cts?.Dispose();
        }
    }

    private async Task TimeoutWithRebirthAsync(string thingId, CancellationToken cancellationToken)
    {
        await Task.Delay(Delay.rebirthProcessingDelay, cancellationToken);

        var sendRebirthOpResult = await SendRebirthCommandAsync(thingId, PriorityLevel.Low);

        Assert.True(sendRebirthOpResult.IsSuccess);
    }

    private async Task Setup_DittoDevice_Async(string dittoDevice)
    {
        await CleanQueueAsync();
        _testOutputHelper.WriteLine("Cleaned Queue successfully line 85.");

        var dittoOpResult = await _dittoClient.GetThingByIdAsync(dittoDevice);
        _testOutputHelper.WriteLine($"Fetched Ditto Thing with success: {dittoOpResult.IsSuccess}. line 88.");
        Assert.True(dittoOpResult.IsSuccess);

        var deviceHealthy = SeedDevices.DeviceSeed(
            dittoOpResult.Result!
        );

        var createOpResult = await _dittoClient.PutThingAsync(deviceHealthy);

        Assert.True(createOpResult.IsSuccess);

        await Task.Delay(Delay.dittoConnectionDelay);
    }

    private async Task<IVoidOperationResult> SendRebirthCommandAsync(string thingId, PriorityLevel priorityLevel = PriorityLevel.High)
    {
        var command = priorityLevel == PriorityLevel.Low
            ? Command.DeviceRebirthCommand
            : Command.NodeRebirthCommand;

        var jsonBody = """
        {
            "value": true
        }
        """;

        var sendCommandOpResult = await _dittoClient.PostCommandAsync(thingId, command, jsonBody, timeout: 30);

        return sendCommandOpResult;
    }
}