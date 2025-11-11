using DAE.Authentication.Client.Resource;
using DAE.Authentication.Client.User;
using DAE.Authentication.Client.UserManager;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Results;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DAE.IoT.Integration.Tests.Common;
using DAE.IoT.Integration.Tests.Configs;
using DAE.IoT.Integration.Tests.Constants;
using DAE.IoT.Integration.Tests.Entities;
using DAE.IoT.Integration.Tests.Entities.Constants;
using DAE.IoT.Integration.Tests.Entities.Resources;
using DTx.Base.Common.OperationResultBase;
using DTx.Base.Domain.Common;
using FluentAssertions;
using Microsoft.Extensions.Options;

namespace DAE.IoT.Integration.Tests.EndpointTests.ManagerTests.TimeseriesTests;

[Collection("InfluxDBTests")]
[CollectionDefinition("InfluxDBTests", DisableParallelization = true)]
public class GetMetricHistoryByThing
(
    IOptions<TenantInfo> tenantInfo,
    IUnitOfWork unitofWork,
    RegularUserConfig regularUserConfig,
    IUserPermissionManager<KCTestHelperBase> userPermissionManager,
    IUserManager<UserManagerClient> userManager,
    IResourceManager<KCTestHelperBase> resourceClient,
    IInfluxDBService influxService,
    IDittoClient<DittoSuperAdminClient> dittoSuperAdminClient
)
    : ApiCall
    (
        unitofWork,
        regularUserConfig,
        userPermissionManager,
        userManager,
        resourceClient,
        influxService,
        dittoSuperAdminClient
    )
{
    private readonly string _timeseriesNamespace = "history";
    private readonly string _operation = Operation.Get;
    private readonly string _testType = TestType.Manager;
    private readonly string _dateTimeFormat = DatetimeFormat.datetimeFormat;
    private readonly string _tenantId = tenantInfo.Value.TenantId;

    [Theory, CleanUpInfluxDB]
    [InlineData(Permission.SuperAdmin)]
    [InlineData(Permission.IotManager)]
    public async Task GetMetricHistoryByThingId_ShouldReturn200OK_IfRequestIsValid(string permission)
    {
        InsertDeviceParams insParams;
        IOperationResult<InfluxHistoryResult> opGetResponse;

        //Arrange
        var (thingId, node, assetGroup) = SeedDevices.GenerateIdentifiers();
        var from = DateTime.UtcNow.ToString(_dateTimeFormat);
        insParams = SeedDevices.CreateDeviceParams(thingId, node, assetGroup);
        await Setup_ThingInflux_Async(insParams, thingId);

        //Act
        opGetResponse =
            await ServiceFactory
            .GetITimeseriesRouterClient(permission)
            .GetHistoryByThingIdAsync(
                _tenantId,
                insParams.Thing,
                new Dictionary<string, string>
                {
                    { "from", from }
                });

        //Assert
        opGetResponse.ShouldBeSuccess();
        AssertThingAttributesById(insParams, opGetResponse);
    }

    [Theory, CleanUpInfluxDB]
    [InlineData(Permission.Anonymous)]
    public async Task GetMetricHistoryByThingId_ShouldReturn401_IfRequestMadeAsAnonymous(string permission)
    {
        InsertDeviceParams insParams;
        IOperationResult<InfluxHistoryResult> opGetResponse;

        //Arrange
        var (thingId, node, assetGroup) = SeedDevices.GenerateIdentifiers();
        insParams = SeedDevices.CreateDeviceParams(thingId, node, assetGroup);
        await Setup_ThingInflux_Async(insParams, thingId);

        //Act
        opGetResponse =
            await ServiceFactory
            .GetITimeseriesRouterClient(permission)
            .GetHistoryByThingIdAsync(
                _tenantId,
                insParams.Thing,
                new Dictionary<string, string>()
            );

        //Assert
        opGetResponse.ShouldBeUnauthorized();
    }

    [Theory, CleanUpInfluxDB]
    [InlineData(Permission.RegularUser)]
    public async Task GetMetricHistoryByThingId_ShouldReturn403_IfRequestMadeAsRegularClient_WithoutPermission(string permission)
    {
        InsertDeviceParams insParams;
        IOperationResult<InfluxHistoryResult> opGetResponse;

        //Arrange
        var (thingId, node, assetGroup) = SeedDevices.GenerateIdentifiers();
        insParams = SeedDevices.CreateDeviceParams(thingId, node, assetGroup);
        await Setup_ThingInflux_Async(insParams, thingId);

        //Act
        opGetResponse =
            await ServiceFactory
            .GetITimeseriesRouterClient(permission)
            .GetHistoryByThingIdAsync(
                _tenantId,
                insParams.Thing,
                new Dictionary<string, string>()
            );

        //Assert
        opGetResponse.ShouldBeForbidden();
    }

    [Theory, CleanUpInfluxDB]
    [InlineData(Permission.RegularUser)]
    public async Task GetMetricHistoryByThingId_ShouldReturn200OK_IfRequestMadeAsRegularClient_WithPermission(string permission)
    {
        InsertDeviceParams insParams;
        string? deviceId = null;
        string userId = string.Empty;
        IOperationResult<InfluxHistoryResult> opGetResponse;
        var from = DateTime.Now.ToString(_dateTimeFormat);
        var scope = string.Empty;

        try
        {
            //Arrange
            scope = Scopes.DevicesRead;
            var (thingId, node, assetGroup) = SeedDevices.GenerateIdentifiers();
            var persistInKeykloak = true;
            insParams = SeedDevices.CreateDeviceParams(thingId, node, assetGroup);

            userId = (await GetUserAsync(_regularUserConfig.Username)).Result!.Id;

            deviceId = await Setup_ThingInflux_Async(insParams, thingId, persistInKeykloak: persistInKeykloak);

            await AddScopeToUserAndAssertAsync(userId, scope, deviceId!);

            //Act
            opGetResponse =
                await ServiceFactory
                .GetITimeseriesRouterClient(permission)
                .GetHistoryByThingIdAsync(
                    _tenantId,
                    insParams.Thing,
                    new Dictionary<string, string>
                    {
                       { "from", from }
                    }
                );

            //Assert
            opGetResponse.ShouldBeSuccess();
            AssertThingAttributesById(insParams, opGetResponse);
        }
        finally
        {
            await Handle_Rollback_Async(deviceId);
            await RemoveScopeToUserAndAssertAsync(userId, scope!, deviceId!);
        }
    }

    private static void AssertThingAttributesById(InsertDeviceParams insParams, IOperationResult<InfluxHistoryResult> opGetResponse)
    {
        opGetResponse.Result!.Metrics.Count.Should().Be(1);
        opGetResponse.Result.Measurement.Should().Be(insParams.Measurement);
        opGetResponse.Result.NodeId.Should().Be(insParams.NodeId);
        opGetResponse.Result.AssetGroup.Should().Be(insParams.AssetGroup);

        var historyMetric = opGetResponse.Result.Metrics[0];

        Assert.Equal($"{historyMetric.Value}", $"{insParams.Value}");
        historyMetric.Alias.Should().Be(insParams.Alias);
        historyMetric.Name.Should().Be(insParams.Name);
        historyMetric.Type.Should().Be(insParams.Type);
    }

    private async Task Handle_Rollback_Async(string? parentResourceId = null, string? childResourceId = null)
    {
        if (!string.IsNullOrEmpty(childResourceId))
        {
            await RollbackResourceKeycloakAsync(childResourceId);
        }

        if (!string.IsNullOrEmpty(parentResourceId))
        {
            await RollbackResourceKeycloakAsync(parentResourceId);
        }
    }
}