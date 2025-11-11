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
public class GetAggregationHistoryByThing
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
    public async Task GetMetricHistoryByThingId_ShouldReturn200OK_IfRequestIsValid_BySuperAdminOrIotManager(string permission)
    {
        InsertDeviceParams insParams;
        IOperationResult<List<AggregatedMetricResult>> opGetResponse;

        //Arrange
        var (aggr, window) = (Aggregation.Mean, Window.OneSecond);
        var (thingId, node, assetGroup) = SeedDevices.GenerateIdentifiers();
        var from = DateTime.UtcNow.ToString(_dateTimeFormat);
        insParams = SeedDevices.CreateDeviceParams(thingId, node, assetGroup);
        await Setup_ThingInflux_Async(insParams, thingId);

        //Act
        opGetResponse =
            await ServiceFactory
            .GetITimeseriesRouterClient(permission)
            .GetAgregationByThingIdAsync(
                _tenantId,
                insParams.Thing,
                new Dictionary<string, string>
                {
                    { "from", from },
                    { "aggregation", aggr },
                    { "window", window }
                });

        //Assert
        opGetResponse.ShouldBeSuccess();
    }

    [Theory, CleanUpInfluxDB]
    [InlineData(Permission.Anonymous)]
    public async Task GetMetricHistoryByThingId_ShouldReturn401_IfRequestMadeAsAnonymous(string permission)
    {
        InsertDeviceParams insParams;
        IOperationResult<List<AggregatedMetricResult>> opGetResponse;

        //Arrange
        var (thingId, node, assetGroup) = SeedDevices.GenerateIdentifiers();
        insParams = SeedDevices.CreateDeviceParams(thingId, node, assetGroup);
        await Setup_ThingInflux_Async(insParams, thingId);

        //Act
        opGetResponse =
            await ServiceFactory
            .GetITimeseriesRouterClient(permission)
            .GetAgregationByThingIdAsync(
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
        IOperationResult<List<AggregatedMetricResult>> opGetResponse;

        //Arrange
        var (thingId, node, assetGroup) = SeedDevices.GenerateIdentifiers();
        insParams = SeedDevices.CreateDeviceParams(thingId, node, assetGroup);
        await Setup_ThingInflux_Async(insParams, thingId);

        //Act
        opGetResponse =
            await ServiceFactory
            .GetITimeseriesRouterClient(permission)
            .GetAgregationByThingIdAsync(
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
        IOperationResult<List<AggregatedMetricResult>> opGetResponse;
        var from = DateTime.Now.ToString(_dateTimeFormat);
        var scope = string.Empty;
        var (aggr, window) = (Aggregation.Mean, Window.OneSecond);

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
                .GetAgregationByThingIdAsync(
                    _tenantId,
                    insParams.Thing,
                    new Dictionary<string, string>
                    {
                        { "from", from },
                        { "aggregation", aggr },
                        { "window", window }
                    }
                );

            //Assert
            opGetResponse.ShouldBeSuccess();
        }
        finally
        {
            await Handle_Rollback_Async(deviceId);
            await RemoveScopeToUserAndAssertAsync(userId, scope!, deviceId!);
        }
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