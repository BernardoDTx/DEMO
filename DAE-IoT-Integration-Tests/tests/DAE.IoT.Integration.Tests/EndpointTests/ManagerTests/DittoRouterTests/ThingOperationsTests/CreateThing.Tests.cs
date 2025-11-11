using DAE.Authentication.Client.Resource;
using DAE.Authentication.Client.User;
using DAE.Authentication.Client.UserManager;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DAE.IoT.Integration.Tests.Configs;
using DAE.IoT.Integration.Tests.Entities;
using DAE.IoT.Integration.Tests.Entities.Constants;
using DAE.IoT.Integration.Tests.Entities.Resources;
using DAE.IoT.Manager.Client.Entities.DittoRouter;
using DTx.Base.Common.OperationResultBase;
using DTx.Base.Domain.Common;
using Microsoft.Extensions.Options;

namespace DAE.IoT.Integration.Tests.EndpointTests.ManagerTests.DittoRouterTests.ThingOperationsTests;

public class CreateThingTests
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
    private readonly IDittoClient<DittoSuperAdminClient> _dittoSuperAdminClient = dittoSuperAdminClient;
    private readonly IDittoRouterClient<IotManagerSuperAdminClient> _managerDittoRouterSuperAdminClient = dittoRouterSuperAdminClient;
    private readonly IDittoRouterClient<IotManagerIotClient> _managerDittoRouterIotManagerClient = dittoRouterIotManagerClient;
    private readonly IDittoRouterClient<IotManagerRegularClient> _managerDittoRouterRegularClient = dittoRouterRegularClient;
    private readonly IDittoRouterClient<IotManagerAnonymousClient> _managerDittoRouterAnonymousClient = dittoRouterAnonymousClient;
    private readonly string _tenantId = tenantInfo.Value.TenantId;

    [Fact]
    public async Task CreateThingByIdAsync__ShouldReturn200OK_IfRequestIsValid()
    {
        DittoDevice device = null;
        IVoidOperationResult opCreateResponse = new VoidOperationResult();

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();

            (device, _, _) = await Setup_Thing_Async(nameDevice);

            //Act
            opCreateResponse = await _managerDittoRouterSuperAdminClient.CreateThingByIdAsync(_tenantId, device);

            //Assert
            opCreateResponse.ShouldBeSuccess();
            var getThingOpResult = await _dittoSuperAdminClient.GetThingByIdAsync(device.ThingId);
            getThingOpResult.ShouldBeSuccess();
        }
        finally
        {
            // rollback
            await Handle_Rollback_Async(opCreateResponse, device);
        }
    }

    [Fact]
    public async Task CreateThingByIdAsync__ShouldReturn401_IfRequestMadeAsAnonymous()
    {
        DittoDevice device = null;
        IVoidOperationResult opCreateResponse = new VoidOperationResult();

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();

            (device, _, _) = await Setup_Thing_Async(nameDevice);

            // Act
            opCreateResponse = await _managerDittoRouterAnonymousClient.CreateThingByIdAsync(_tenantId, device);

            // Assert
            opCreateResponse.ShouldBeUnauthorized();
        }
        finally
        {
            // rollback
            await Handle_Rollback_Async(opCreateResponse, device);
        }
    }

    [Fact]
    public async Task CreateThingByIdAsync__ShouldReturn403_IfRequestMadeWithoutPermissions()
    {
        DittoDevice device = null;
        IVoidOperationResult opCreateResponse = new VoidOperationResult();

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            // Act
            opCreateResponse = await _managerDittoRouterRegularClient.CreateThingByIdAsync(_tenantId, device);

            // Assert
            opCreateResponse.ShouldBeForbidden();
        }
        finally
        {
            // rollback
            await Handle_Rollback_Async(opCreateResponse, device);
        }
    }

    [Fact]
    public async Task CreateThingByIdAsync__ShouldReturnError_IfIotManagerClientTryToCreate()
    {
        DittoDevice device = null;
        IVoidOperationResult opCreateResponse = new VoidOperationResult();

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();

            (device, _, _) = await Setup_Thing_Async(nameDevice);

            // Act
            opCreateResponse = await _managerDittoRouterIotManagerClient.CreateThingByIdAsync(_tenantId, device);

            // Assert
            opCreateResponse.ShouldBeForbiddenToModifyThingInDitto(device.ThingId);
        }
        finally
        {
            // rollback
            await Handle_Rollback_Async(opCreateResponse, device);
        }
    }

    private async Task Handle_Rollback_Async(IVoidOperationResult opResultCreate, DittoDevice? device, string[]? keycloakIds = null)
    {
        if (opResultCreate != null && opResultCreate.IsSuccess)
        {
            await _dittoSuperAdminClient.DeleteThingByIdAsync(device.ThingId);
        }

        if (keycloakIds != null && keycloakIds.Count() > 0)
        {
            await RollbackResourcesKeycloakAsync(keycloakIds);
        }
    }
}