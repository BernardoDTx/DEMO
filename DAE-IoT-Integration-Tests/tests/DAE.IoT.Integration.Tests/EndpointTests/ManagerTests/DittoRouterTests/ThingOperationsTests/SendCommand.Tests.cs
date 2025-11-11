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

public class SendCommandTests
(
    IOptions<TenantInfo> tenantInfo,
    IUnitOfWork unitofWork,
    RegularUserConfig regularUserConfig,
    IUserPermissionManager<KCTestHelperBase> userPermissionManager,
    IUserManager<UserManagerClient> userManager,
    IResourceManager<KCTestHelperBase> resourceClient,
    IDittoRouterClient<IotManagerSuperAdminClient> dittoRouterSuperAdminClient,
    IDittoRouterClient<IotManagerIotClient> dittoRouterIotManagerClient,
    IDittoRouterClient<IotManagerRegularClient> dittoRouterRegularClient,
    IDittoRouterClient<IotManagerAnonymousClient> dittoRouterAnonymousClient,
    IDittoClient<DittoSuperAdminClient> dittoSuperAdminClient,
    IInfluxDBService influxService
    )
    : ApiCall(unitofWork, regularUserConfig, userPermissionManager, userManager, resourceClient, influxService, dittoSuperAdminClient)
{
    private readonly IDittoClient<DittoSuperAdminClient> _dittoSuperAdminClient = dittoSuperAdminClient;
    private readonly IDittoRouterClient<IotManagerSuperAdminClient> _managerDittoRouterSuperAdminClient = dittoRouterSuperAdminClient;
    private readonly IDittoRouterClient<IotManagerIotClient> _managerDittoRouterIotManagerClient = dittoRouterIotManagerClient;
    private readonly IDittoRouterClient<IotManagerRegularClient> _managerDittoRouterRegularClient = dittoRouterRegularClient;
    private readonly IDittoRouterClient<IotManagerAnonymousClient> _managerDittoRouterAnonymousClient = dittoRouterAnonymousClient;
    private readonly string _tenantId = tenantInfo.Value.TenantId;

    [Theory]
    [InlineData(true, Permission.SuperAdmin)]
    [InlineData(false, Permission.IotManager)]
    public async Task SendCommandAsync__ShouldReturn200OK_IfRequestIsValid(bool isSuperAdmin, string permission)
    {
        DittoDevice device = null;
        IVoidOperationResult opSendCommandResponse = new VoidOperationResult();

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            var commandValue =
               new SingleCommandRequestBody
               (
                    Name: null,
                    MetricId: "13",
                    Value: "5.6"
               );

            await Task.Delay(Delay.dittoWriteDelay);

            //Act
            opSendCommandResponse = isSuperAdmin
                                    ? await _managerDittoRouterSuperAdminClient.SendCommandByThingIdAsync(_tenantId, commandValue, device.ThingId)
                                    : await _managerDittoRouterIotManagerClient.SendCommandByThingIdAsync(_tenantId, commandValue, device.ThingId);

            //Assert
            opSendCommandResponse.ShouldBeSuccess();
        }
        finally
        {
            // rollback
            await Handle_Rollback_Async(device);
        }
    }

    [Fact]
    public async Task SendCommandAsync__ShouldReturn200OK_IfRequestIsValidMadeByRegularUser()
    {
        DittoDevice device = null;
        string parentKeycloakId = null;
        string keycloakId = null;
        string userId = string.Empty;
        string scope = null;
        IVoidOperationResult opSendCommandResponse = new VoidOperationResult();

        try
        {
            //Arrange
            scope = Scopes.DevicesCommand;
            var thingId = SeedDevices.GenerateThingId();
            var persistInKeykloak = true;

            var commandValue =
               new SingleCommandRequestBody
               (
                    Name: null,
                    MetricId: "13",
                    Value: "5.6"
               );

            userId = (await GetUserAsync(_regularUserConfig.Username)).Result!.Id;

            (device, parentKeycloakId, keycloakId) = await Setup_Thing_Async(thingId, persistInKeykloak: persistInKeykloak);

            await AddScopeToUserAndAssertAsync(userId, scope, keycloakId);

            await Task.Delay(Delay.dittoWriteDelay);
            //Act
            opSendCommandResponse = await _managerDittoRouterRegularClient.SendCommandByThingIdAsync(_tenantId, commandValue, device.ThingId);

            //Assert
            opSendCommandResponse.ShouldBeSuccess();
        }
        finally
        {
            await Handle_Rollback_Async(device, parentKeycloakId, keycloakId);
            await RemoveScopeToUserAndAssertAsync(userId, scope, keycloakId);
        }
    }

    [Fact]
    public async Task SendCommandAsync__ShouldReturn401_IfRequestMadeAsAnonymous()
    {
        DittoDevice device = null;
        IVoidOperationResult opSendCommandResponse = new VoidOperationResult();

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            var commandValue =
               new SingleCommandRequestBody
               (
                    Name: null,
                    MetricId: "13",
                    Value: "5.6"
               );

            await Task.Delay(Delay.dittoWriteDelay);
            //Act
            opSendCommandResponse = await _managerDittoRouterAnonymousClient.SendCommandByThingIdAsync(_tenantId, commandValue, device.ThingId);

            //Assert
            opSendCommandResponse.ShouldBeUnauthorized();
        }
        finally
        {
            // rollback
            await Handle_Rollback_Async(device);
        }
    }

    [Fact]
    public async Task SendCommandAsync__ShouldReturn403_IfRequestMadeWithoutPermissions()
    {
        DittoDevice device = null;
        IVoidOperationResult opSendCommandResponse = new VoidOperationResult();
        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            var commandValue =
               new SingleCommandRequestBody
               (
                    Name: null,
                    MetricId: "13",
                    Value: "5.6"
               );

            await Task.Delay(Delay.dittoWriteDelay);

            //Act
            opSendCommandResponse = await _managerDittoRouterRegularClient.SendCommandByThingIdAsync(_tenantId, commandValue, device.ThingId);

            //Assert
            opSendCommandResponse.ShouldBeForbidden();
        }
        finally
        {
            // rollback
            await Handle_Rollback_Async(device);
        }
    }

    [Theory]
    [InlineData(Permission.SuperAdmin)]
    [InlineData(Permission.IotManager)]
    public async Task SendCommandAsync__ShouldReturnNotFound_IfDeviceDidNotExists(string permission)
    {
        //Arrange
        IVoidOperationResult opSendCommandResponse = new VoidOperationResult();
        var thingId = SeedDevices.GenerateThingId();

        var commandValue =
               new SingleCommandRequestBody
               (
                    Name: null,
                    MetricId: "13",
                    Value: "5.6"
               );

        await Task.Delay(Delay.dittoWriteDelay);

        //Act
        opSendCommandResponse = permission == Permission.SuperAdmin
            ? await _managerDittoRouterSuperAdminClient.SendCommandByThingIdAsync(_tenantId, commandValue, thingId)
            : await _managerDittoRouterIotManagerClient.SendCommandByThingIdAsync(_tenantId, commandValue, thingId);

        //Assert
        opSendCommandResponse.ShouldBeNotFoundInManager();
    }

    [Fact]
    public async Task SendCommandAsync_ShouldReturn404_IfRequestMadeAsRegularUser_And_DeviceDidNotExists()
    {
        //Arrange
        IVoidOperationResult opSendCommandResponse = new VoidOperationResult();
        var thingId = SeedDevices.GenerateThingId();

        var commandValue =
               new SingleCommandRequestBody
               (
                    Name: null,
                    MetricId: "13",
                    Value: "5.6"
               );

        await Task.Delay(Delay.dittoWriteDelay);

        //Act
        opSendCommandResponse = await _managerDittoRouterRegularClient.SendCommandByThingIdAsync(_tenantId, commandValue, thingId);

        //Assert
        opSendCommandResponse.ShouldBeNotFoundInManager();
    }
}