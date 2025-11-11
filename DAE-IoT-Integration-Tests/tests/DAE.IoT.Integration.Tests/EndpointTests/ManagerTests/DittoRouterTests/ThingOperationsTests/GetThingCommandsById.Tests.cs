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

public class GetThingCommandByIdTests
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
    public async Task GetThingCommandsById_ShouldReturn200OK_IfRequestIsValid_And_WithPermissions(string permission)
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
                ? await _managerDittoRouterSuperAdminClient.GetThingCommandsByIdAsync(_tenantId, device.ThingId)
                : await _managerDittoRouterIotManagerClient.GetThingCommandsByIdAsync(_tenantId, device.ThingId);

            //Assert
            opGetResponse.ShouldBeSuccess();
            AssertThingCommandListsAreEqual(opGetResponse, expectedCommands);
        }
        finally
        {
            await Handle_Rollback_Async(opGetResponse, device);
        }
    }

    [Fact]
    public async Task GetThingCommandsById_ShouldReturn401_IfRequestMadeAsAnonymous()
    {
        DittoDevice device = null;
        IOperationResult<List<ThingCommand>> opGetResponse = new OperationResult<List<ThingCommand>>();

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            //Act
            opGetResponse = await _managerDittoRouterAnonymousClient.GetThingCommandsByIdAsync(_tenantId, device.ThingId);

            //Assert
            opGetResponse.ShouldBeUnauthorized();
        }
        finally
        {
            await Handle_Rollback_Async(opGetResponse, device);
        }
    }

    [Fact]
    public async Task GetThingCommandsById_ShouldReturn403_IfRequestMadeAsRegularClient_WithoutPermissions()
    {
        DittoDevice device = null;
        IOperationResult<List<ThingCommand>> opGetResponse = new OperationResult<List<ThingCommand>>();

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            //Act
            opGetResponse = await _managerDittoRouterRegularClient.GetThingCommandsByIdAsync(_tenantId, device.ThingId);

            //Assert
            opGetResponse.ShouldBeForbidden();
        }
        finally
        {
            await Handle_Rollback_Async(opGetResponse, device);
        }
    }

    [Fact]
    public async Task GetThingCommandsById_ShouldReturn200OK_IfRequestMadeAsRegularClient_WithPermission()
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
            var thingId = SeedDevices.GenerateThingId();
            var persistInKeykloak = true;
            var expectedCommands = await SetupThingCommandsAsync();
            userId = (await GetUserAsync(_regularUserConfig.Username)).Result!.Id;

            (device, parentKeycloakId, keycloakId) = await Setup_Thing_Async(thingId, persistInKeykloak: persistInKeykloak);

            await AddScopeToUserAndAssertAsync(userId, scope, keycloakId);

            //Act
            opGetResponse = await _managerDittoRouterRegularClient.GetThingCommandsByIdAsync(_tenantId, device.ThingId);

            //Assert
            opGetResponse.ShouldBeSuccess();
            AssertThingCommandListsAreEqual(opGetResponse, expectedCommands);
        }
        finally
        {
            await Handle_Rollback_Async(opGetResponse, device, parentKeycloakId, keycloakId);
            await RemoveScopeToUserAndAssertAsync(userId, scope, keycloakId);
        }
    }

    [Theory]
    [InlineData(Permission.SuperAdmin)]
    [InlineData(Permission.IotManager)]
    public async Task GetThingCommandsById_ShouldReturnNotFound_IfDeviceDidNotExists(string permission)
    {
        //Arrange
        IOperationResult<List<ThingCommand>> opGetResponse = new OperationResult<List<ThingCommand>>();
        var thingId = SeedDevices.GenerateThingId();

        //Act
        opGetResponse = permission == Permission.SuperAdmin
            ? await _managerDittoRouterSuperAdminClient.GetThingCommandsByIdAsync(_tenantId, thingId)
            : await _managerDittoRouterIotManagerClient.GetThingCommandsByIdAsync(_tenantId, thingId);

        //Assert
        opGetResponse.ShouldBeNotFoundInManager();
    }

    [Fact]
    public async Task GetThingCommandsById_ShouldReturn403_IfRequestMadeAsRegularUser_And_DeviceDidNotExists()
    {
        //Arrange
        IOperationResult<List<ThingCommand>> opGetResponse = new OperationResult<List<ThingCommand>>();

        string thingId = SeedDevices.GenerateThingId();

        //Act
        opGetResponse = await _managerDittoRouterRegularClient.GetThingCommandsByIdAsync(_tenantId, thingId);

        //Assert
        opGetResponse.ShouldBeForbidden();
    }

    private async Task<List<ThingCommand>> SetupThingCommandsAsync()
    {
        return new List<ThingCommand>
        {
            new ThingCommand("Device Control", "Boolean", "10", false),
            new ThingCommand("Meeting room switch", "Boolean", "11", false),
            new ThingCommand("Light Dimming", "Float", "13", null),
            new ThingCommand("Brightness", "Float", "16", 112)
        };
    }

    private static void AssertThingCommandListsAreEqual(IOperationResult<List<ThingCommand>> opGetResponse, List<ThingCommand> expectedCommands)
    {
        Assert.Equal(expectedCommands.Count, opGetResponse.Result.Count);
        for (int i = 0; i < expectedCommands.Count; i++)
        {
            var expected = expectedCommands[i];
            var actual = opGetResponse.Result[i];

            Assert.Equal(expected.Name, actual.Name);
            Assert.Equal(expected.DataType, actual.DataType);
            Assert.Equal(expected.MetricId, actual.MetricId);
        }
    }

    private async Task Handle_Rollback_Async(IOperationResult<List<ThingCommand>> opResultget, DittoDevice? device, string? parentResourceId = null, string? deviceResourceId = null)
    {
        if (device != null)
        {
            await _dittoSuperAdminClient.DeleteThingByIdAsync(device.ThingId);
        }

        if (!string.IsNullOrEmpty(deviceResourceId))
        {
            await RollbackResourceKeycloakAsync(deviceResourceId);
        }

        if (!string.IsNullOrEmpty(parentResourceId))
        {
            await RollbackResourceKeycloakAsync(parentResourceId);
        }
    }
}