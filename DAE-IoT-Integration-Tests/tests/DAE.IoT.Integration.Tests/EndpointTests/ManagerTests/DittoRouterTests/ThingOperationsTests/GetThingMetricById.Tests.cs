using DAE.Authentication.Client.Resource;
using DAE.Authentication.Client.User;
using DAE.Authentication.Client.UserManager;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DAE.IoT.Integration.Tests.Configs;
using DAE.IoT.Integration.Tests.Constants;
using DAE.IoT.Integration.Tests.Entities;
using DAE.IoT.Integration.Tests.Entities.Constants;
using DAE.IoT.Integration.Tests.Entities.Resources;
using DAE.IoT.Manager.Client.Entities.DittoRouter;
using DTx.Base.Common.OperationResultBase;
using DTx.Base.Domain.Common;
using Microsoft.Extensions.Options;

namespace DAE.IoT.Integration.Tests.EndpointTests.ManagerTests.DittoRouterTests.ThingOperationsTests;

public class GetThingMetricsByIdTests
(
    IOptions<TenantInfo> tenantInfo,
    IUnitOfWork unitofWork,
    RegularUserConfig regularUserConfig,
    IUserPermissionManager<KCTestHelperBase> userPermissionManager,
    IUserManager<UserManagerClient> userManager,
    IResourceManager<KCTestHelperBase> resourceClient,
    IInfluxDBService influxService,
    IDittoClient<DittoSuperAdminClient> dittoSuperAdminClient,
    IDittoRouterClient<IotManagerSuperAdminClient> dittoRouterSuperAdminClient,
    IDittoRouterClient<IotManagerIotClient> dittoRouterIotManagerClient,
    IDittoRouterClient<IotManagerRegularClient> dittoRouterRegularClient,
    IDittoRouterClient<IotManagerAnonymousClient> dittoRouterAnonymousClient)
    : ApiCall(unitofWork, regularUserConfig, userPermissionManager, userManager, resourceClient, influxService, dittoSuperAdminClient)
{
    private readonly IDittoClient<DittoSuperAdminClient> _dittoSuperAdminClient = dittoSuperAdminClient;
    private readonly IDittoRouterClient<IotManagerSuperAdminClient> _managerDittoRouterSuperAdminClient = dittoRouterSuperAdminClient;
    private readonly IDittoRouterClient<IotManagerIotClient> _managerDittoRouterIotManagerClient = dittoRouterIotManagerClient;
    private readonly IDittoRouterClient<IotManagerRegularClient> _managerDittoRouterRegularClient = dittoRouterRegularClient;
    private readonly IDittoRouterClient<IotManagerAnonymousClient> _managerDittoRouterAnonymousClient = dittoRouterAnonymousClient;
    private readonly string _tenantId = tenantInfo.Value.TenantId;

    [Theory]
    [InlineData(Permission.SuperAdmin)]
    [InlineData(Permission.IotManager)]
    public async Task GetThingMetricssById_ShouldReturn200OK_IfRequestIsValid_And_WithPermissions(string permission)
    {
        DittoDevice device = null;
        IOperationResult<List<ThingCommand>> opGetResponse = new OperationResult<List<ThingCommand>>();

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            var expectedCommands = await SetupThingCommandsAsync();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            //Act
            opGetResponse = permission == Permission.SuperAdmin
                ? await _managerDittoRouterSuperAdminClient.GetThingMetricsByIdAsync(_tenantId, device.ThingId)
                : await _managerDittoRouterIotManagerClient.GetThingMetricsByIdAsync(_tenantId, device.ThingId);

            //Assert
            opGetResponse.ShouldBeSuccess();
            AssertThingCommandListsAreEqual(opGetResponse, expectedCommands);
        }
        finally
        {
            await Handle_Rollback_Async(device);
        }
    }

    [Fact]
    public async Task GetThingMetricssById_ShouldReturn401_IfRequestMadeAsAnonymous()
    {
        DittoDevice device = null;
        IOperationResult<List<ThingCommand>> opGetResponse = new OperationResult<List<ThingCommand>>();

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            //Act
            opGetResponse = await _managerDittoRouterAnonymousClient.GetThingMetricsByIdAsync(_tenantId, device.ThingId);

            //Assert
            opGetResponse.ShouldBeUnauthorized();
        }
        finally
        {
            await Handle_Rollback_Async(device);
        }
    }

    [Fact]
    public async Task GetThingMetricssById_ShouldReturn403_IfRequestMadeAsRegularClient_WithoutPermissions()
    {
        DittoDevice device = null;
        IOperationResult<List<ThingCommand>> opGetResponse = new OperationResult<List<ThingCommand>>();

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            //Act
            opGetResponse = await _managerDittoRouterRegularClient.GetThingMetricsByIdAsync(_tenantId, device.ThingId);

            //Assert
            opGetResponse.ShouldBeForbidden();
        }
        finally
        {
            await Handle_Rollback_Async(device);
        }
    }

    [Fact]
    public async Task GetThingMetricssById_ShouldReturn200OK_IfRequestMadeAsRegularClient_WithPermission()
    {
        DittoDevice device = null;
        string parentKeycloakId = null;
        string keycloakId = null;
        string userId = string.Empty;
        string scope = null;
        IOperationResult<List<ThingCommand>> opGetResponse = new OperationResult<List<ThingCommand>>();

        try
        {
            //Arrange
            scope = Scopes.DevicesRead;
            var nameDevice = SeedDevices.GenerateThingId();
            var persistInKeykloak = true;
            var expectedCommands = await SetupThingCommandsAsync();
            userId = (await GetUserAsync(_regularUserConfig.Username)).Result!.Id;

            (device, parentKeycloakId, keycloakId) = await Setup_Thing_Async(nameDevice, persistInKeykloak: persistInKeykloak);

            await AddScopeToUserAndAssertAsync(userId, scope, keycloakId);

            //Act
            opGetResponse = await _managerDittoRouterRegularClient.GetThingMetricsByIdAsync(_tenantId, device.ThingId);

            //Assert
            opGetResponse.ShouldBeSuccess();
            AssertThingCommandListsAreEqual(opGetResponse, expectedCommands);
        }
        finally
        {
            await Handle_Rollback_Async(device, parentKeycloakId, keycloakId);
            await RemoveScopeToUserAndAssertAsync(userId, scope, keycloakId);
        }
    }

    [Theory]
    [InlineData(Permission.SuperAdmin)]
    [InlineData(Permission.IotManager)]
    public async Task GetThingMetricssById_ShouldReturnNotFound_IfDeviceDidNotExists(string permission)
    {
        //Arrange
        IOperationResult<List<ThingCommand>> opGetResponse = new OperationResult<List<ThingCommand>>();
        var thingId = SeedDevices.GenerateThingId();

        //Act
        opGetResponse = permission == Permission.SuperAdmin
            ? await _managerDittoRouterSuperAdminClient.GetThingMetricsByIdAsync(_tenantId, thingId)
            : await _managerDittoRouterIotManagerClient.GetThingMetricsByIdAsync(_tenantId, thingId);

        //Assert
        opGetResponse.ShouldBeNotFoundInManager();
    }

    [Fact]
    public async Task GetThingMetricssById_ShouldReturn403_IfRequestMadeAsRegularUser_And_DeviceDidNotExists()
    {
        //Arrange
        IOperationResult<List<ThingCommand>> opGetResponse = new OperationResult<List<ThingCommand>>();

        string thingId = SeedDevices.GenerateThingId();

        //Act
        opGetResponse = await _managerDittoRouterRegularClient.GetThingMetricsByIdAsync(_tenantId, thingId);

        //Assert
        opGetResponse.ShouldBeForbidden();
    }

    private async Task<List<ThingCommand>> SetupThingCommandsAsync()
    {
        return new List<ThingCommand>
        {
            new ThingCommand("Device Control", "Boolean", "10", false),
            new ThingCommand("Meeting room switch", "Boolean", "11", false),
            new ThingCommand("Room temperature", "Double", "12", 20.11),
            new ThingCommand("Light Dimming", "Float", "13", null),
            new ThingCommand("Temperature", "Double", "14", 20.1),
            new ThingCommand("Wind Force", "Integer", "15", 35),
            new ThingCommand("Brightness", "Float", "16", 112),
            new ThingCommand("GPS Date & Time synchronized", "Boolean", "17", false),
            new ThingCommand("connectionStatus", null, "connectionStatus", new
            {
                name = "connectionStatus",
                value = new
                {
                    lastMetricAt = new
                    {
                        name = "lastMetricAt",
                        timestamp = 1694790843000
                    }
                }
            })
        };
    }

    private static void AssertThingCommandListsAreEqual(IOperationResult<List<ThingCommand>> opGetResponse, List<ThingCommand> expectedCommands)
    {
        Assert.Equal(9, opGetResponse.Result.Count);
        for (int i = 0; i < expectedCommands.Count; i++)
        {
            var expected = expectedCommands[i];
            var actual = opGetResponse.Result[i];

            Assert.Equal(expected.Name, actual.Name);
            Assert.Equal(expected.DataType, actual.DataType);
            if (actual.Name != "connectionStatus")
            {
                Assert.Equal(expected.MetricId, actual.MetricId);
            }
        }
    }
}