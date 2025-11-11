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

public class DeleteThingTests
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

    [Fact]
    public async Task DeleteThing_ShouldReturn200OK_IfRequestMadeAsSuperAdminIsValid()
    {
        DittoDevice device = null;
        IVoidOperationResult? opDeleteResponse = null;
        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();

            (device, _, _) = await Setup_Thing_Async(nameDevice);

            // Act
            opDeleteResponse = await _managerDittoRouterSuperAdminClient.DeleteThingByIdAsync(_tenantId, device.ThingId);

            await Task.Delay(Delay.dittoWriteDelay);

            //Assert
            opDeleteResponse.ShouldBeSuccess();
            var getThingOpResult = await _dittoSuperAdminClient.GetThingByIdAsync(device.ThingId);
            getThingOpResult.ShouldBeNotFoundInDitto();
        }
        finally
        {
            // rollback
            await Delete_Handle_Rollback_Async(opDeleteResponse, device);
        }
    }

    [Fact]
    public async Task DeleteThing_ShouldReturn401_IfRequestMadeAsAnonymous()
    {
        DittoDevice device = null;
        IVoidOperationResult? opDeleteResponse = null;

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();

            (device, _, _) = await Setup_Thing_Async(nameDevice);

            // Act
            opDeleteResponse = await _managerDittoRouterAnonymousClient.DeleteThingByIdAsync(_tenantId, device.ThingId);

            await Task.Delay(Delay.dittoWriteDelay);

            //Assert
            opDeleteResponse.ShouldBeUnauthorized();
        }
        finally
        {
            // rollback
            await Delete_Handle_Rollback_Async(opDeleteResponse, device);
        }
    }

    [Fact]
    public async Task DeleteThing_ShouldReturn403_IfRequestMadeAsRegularClient()
    {
        DittoDevice device = null;
        IVoidOperationResult? opDeleteResponse = null;

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();

            (device, _, _) = await Setup_Thing_Async(nameDevice);

            //Act
            opDeleteResponse = await _managerDittoRouterRegularClient.DeleteThingByIdAsync(_tenantId, device.ThingId);

            await Task.Delay(Delay.dittoWriteDelay);

            //Assert
            opDeleteResponse.ShouldBeForbidden();
        }
        finally
        {
            // rollback
            await Delete_Handle_Rollback_Async(opDeleteResponse, device);
        }
    }

    [Fact]
    public async Task DeleteThing_ShouldReturn403_IfRequestMadeAsIotManagerClient()
    {
        DittoDevice device = null;
        IVoidOperationResult opDeleteResponse = null;

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();

            (device, _, _) = await Setup_Thing_Async(nameDevice);

            //Act
            opDeleteResponse = await _managerDittoRouterIotManagerClient.DeleteThingByIdAsync(_tenantId, device.ThingId);

            await Task.Delay(Delay.dittoWriteDelay);

            //Assert
            opDeleteResponse.ShouldBeForbidden();
        }
        finally
        {
            // rollback
            await Delete_Handle_Rollback_Async(opDeleteResponse, device);
        }
    }

    [Fact]
    public async Task DeleteThing_ShouldReturnNotFound_IfDeviceDidNotExists()
    {
        //Arrange
        IVoidOperationResult? opDeleteResponse = null;
        var thingId = SeedDevices.GenerateThingId();

        //Act
        opDeleteResponse = await _managerDittoRouterSuperAdminClient.DeleteThingByIdAsync(_tenantId, thingId);

        //Assert
        opDeleteResponse.ShouldBeNotFoundInManager();
    }

    [Theory]
    [InlineData(Permission.SuperAdmin)]
    [InlineData(Permission.IotManager)]
    public async Task DeleteThing_ShouldReturn403_IfDeviceDidNotExists(string permission)
    {
        //Arrange
        IVoidOperationResult? opDeleteResponse = null;
        var thingId = SeedDevices.GenerateThingId();

        //Act
        opDeleteResponse = permission == Permission.RegularUser
        ? await _managerDittoRouterRegularClient.DeleteThingByIdAsync(_tenantId, thingId)
        : await _managerDittoRouterIotManagerClient.DeleteThingByIdAsync(_tenantId, thingId);

        //Assert
        opDeleteResponse.ShouldBeForbidden();
    }

    private async Task Delete_Handle_Rollback_Async(IVoidOperationResult? opResultdelete, DittoDevice? device, string? parentResourceId = null, string? deviceResourceId = null)
    {
        if ((opResultdelete == null && device != null) || (opResultdelete != null && opResultdelete.HasErrors))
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