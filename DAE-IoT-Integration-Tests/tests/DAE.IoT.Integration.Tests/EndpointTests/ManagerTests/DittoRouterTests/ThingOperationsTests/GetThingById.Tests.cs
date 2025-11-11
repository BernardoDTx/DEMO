using DAE.Authentication.Client.Resource;
using DAE.Authentication.Client.User;
using DAE.Authentication.Client.UserManager;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DAE.IoT.Integration.Tests.Common;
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

public class GetThingByIdTests
(
    IOptions<TenantInfo> tenantInfo,
    IUnitOfWork unitofWork,
    RegularUserConfig regularUserConfig,
    IUserPermissionManager<KCTestHelperBase> userPermissionManager,
    IUserManager<UserManagerClient> userManager,
    IResourceManager<KCTestHelperBase> resourceClient,
    IDittoClient<DittoSuperAdminClient> dittoSuperAdminClient,
    IDittoRouterClient<IotManagerSuperAdminClient> dittoRouterSuperAdminClient,
    IDittoRouterClient<IotManagerIotClient> dittoRouterIotManagerClient,
    IDittoRouterClient<IotManagerRegularClient> dittoRouterRegularClient,
    IDittoRouterClient<IotManagerAnonymousClient> dittoRouterAnonymousClient,
    IInfluxDBService influxService)
    : ApiCall(unitofWork, regularUserConfig, userPermissionManager, userManager, resourceClient, influxService, dittoSuperAdminClient)
{
    private readonly IDittoRouterClient<IotManagerSuperAdminClient> _managerDittoRouterSuperAdminClient = dittoRouterSuperAdminClient;
    private readonly IDittoRouterClient<IotManagerIotClient> _managerDittoRouterIotManagerClient = dittoRouterIotManagerClient;
    private readonly IDittoRouterClient<IotManagerRegularClient> _managerDittoRouterRegularClient = dittoRouterRegularClient;
    private readonly IDittoRouterClient<IotManagerAnonymousClient> _managerDittoRouterAnonymousClient = dittoRouterAnonymousClient;
    private readonly string _tenantId = tenantInfo.Value.TenantId;

    [Theory]
    [InlineData(Permission.SuperAdmin)]
    [InlineData(Permission.IotManager)]
    public async Task GetThingById_ShouldReturn200OK_IfRequestIsValid_And_WithPermissions(string permission)
    {
        DittoDevice? device = null;
        IOperationResult<DittoDevice> opGetResponse;

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            //Act
            opGetResponse = permission == Permission.SuperAdmin
                    ? await _managerDittoRouterSuperAdminClient.GetThingByIdAsync(_tenantId, device.ThingId)
                    : await _managerDittoRouterIotManagerClient.GetThingByIdAsync(_tenantId, device.ThingId);

            //Assert
            opGetResponse.ShouldBeSuccess();
            DittoDeviceAssert.AssertDittoDevice(opGetResponse.Result!, device.ThingId, true, true, device.PolicyId);
        }
        finally
        {
            await Handle_Rollback_Async(device);
        }
    }

    [Fact]
    public async Task GetThingById_ShouldReturn401_IfRequestMadeAsAnonymous()
    {
        DittoDevice? device = null;
        IOperationResult<DittoDevice> opGetResponse;

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            //Act
            opGetResponse = await _managerDittoRouterAnonymousClient.GetThingByIdAsync(_tenantId, device.ThingId);

            //Assert
            opGetResponse.ShouldBeUnauthorized();
        }
        finally
        {
            await Handle_Rollback_Async(device);
        }
    }

    [Fact]
    public async Task GetThingById_ShouldReturn403_IfRequestMadeAsRegularClient_WithoutPermissions()
    {
        DittoDevice? device = null;
        IOperationResult<DittoDevice> opGetResponse;

        try
        {
            //Arrange
            var thingId = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(thingId);

            //Act
            opGetResponse = await _managerDittoRouterRegularClient.GetThingByIdAsync(_tenantId, device.ThingId);

            //Assert
            opGetResponse.ShouldBeForbidden();
        }
        finally
        {
            await Handle_Rollback_Async(device);
        }
    }

    [Fact]
    public async Task GetThingById_ShouldReturn200OK_IfRequestMadeAsRegularClient_WithPermission()
    {
        DittoDevice? device = null;
        string? parentKeycloakId = null;
        string? keycloakId = null;
        string userId = string.Empty;
        var scope = string.Empty;
        IOperationResult<DittoDevice> opGetResponse;

        try
        {
            //Arrange
            scope = Scopes.DevicesRead;
            var nameDevice = SeedDevices.GenerateThingId();
            var persistInKeykloak = true;
            userId = (await GetUserAsync(_regularUserConfig.Username)).Result!.Id;

            (device, parentKeycloakId, keycloakId) = await Setup_Thing_Async(nameDevice, persistInKeykloak: persistInKeykloak);

            await AddScopeToUserAndAssertAsync(userId, scope, keycloakId!);

            //Act
            opGetResponse = await _managerDittoRouterRegularClient.GetThingByIdAsync(_tenantId, device.ThingId);

            //Assert
            opGetResponse.ShouldBeSuccess();
            DittoDeviceAssert.AssertDittoDevice(opGetResponse.Result!, device.ThingId, false);
        }
        finally
        {
            await Handle_Rollback_Async(device, parentKeycloakId, keycloakId);
            await RemoveScopeToUserAndAssertAsync(userId, scope, keycloakId!);
        }
    }

    [Theory]
    [InlineData(Permission.SuperAdmin)]
    [InlineData(Permission.IotManager)]
    public async Task GetThingById_ShouldReturnNotFound_IfDeviceDidNotExists(string permission)
    {
        //Arrange
        IOperationResult<DittoDevice> opGetResponse = new OperationResult<DittoDevice>();

        var thingId = SeedDevices.GenerateThingId();

        //Act
        opGetResponse = permission == Permission.SuperAdmin
                ? await _managerDittoRouterSuperAdminClient.GetThingByIdAsync(_tenantId, thingId)
                : await _managerDittoRouterIotManagerClient.GetThingByIdAsync(_tenantId, thingId);

        //Assert
        opGetResponse.ShouldBeNotFoundInDitto();
    }

    [Fact]
    public async Task GetThingById_ShouldReturn403_IfRequestMadeAsRegularUser_And_DeviceDidNotExists()
    {
        //Arrange
        IOperationResult<DittoDevice> opGetResponse;

        var thingId = SeedDevices.GenerateThingId();

        //Act
        opGetResponse = await _managerDittoRouterRegularClient.GetThingByIdAsync(_tenantId, thingId);

        //Assert
        opGetResponse.ShouldBeForbidden();
    }
}