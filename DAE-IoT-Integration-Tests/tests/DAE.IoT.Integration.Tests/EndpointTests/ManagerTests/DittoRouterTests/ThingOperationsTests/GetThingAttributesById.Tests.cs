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
using FluentAssertions;
using Microsoft.Extensions.Options;

namespace DAE.IoT.Integration.Tests.EndpointTests.ManagerTests.DittoRouterTests.ThingOperationsTests;

public class GetThingAttributesByIdTests
(
    IOptions<TenantInfo> tenantInfo,
    IUnitOfWork unitofWork,
    RegularUserConfig regularUserConfig,
    IUserPermissionManager<KCTestHelperBase> userPermissionManager,
    IResourceManager<KCTestHelperBase> resourceClient,
    IUserManager<UserManagerClient> userManager,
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

    [Theory]
    [InlineData(Permission.SuperAdmin)]
    [InlineData(Permission.IotManager)]
    public async Task GetThingAttributesById_ShouldReturn200OK_IfRequestIsValid(string permission)
    {
        DittoDevice device = null;
        IOperationResult<DittoAttributeProperty> opGetResponse = new OperationResult<DittoAttributeProperty>();

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            //Act
            opGetResponse = permission == Permission.SuperAdmin
                ? await _managerDittoRouterSuperAdminClient.GetThingAttributesByIdAsync(_tenantId, device.ThingId)
                : await _managerDittoRouterIotManagerClient.GetThingAttributesByIdAsync(_tenantId, device.ThingId);

            //Assert
            opGetResponse.ShouldBeSuccess();
            AssertThingAttributesById(device, opGetResponse);
        }
        finally
        {
            await Handle_Rollback_Async(device);
        }
    }

    [Fact]
    public async Task GetThingAttributesById_ShouldReturn401_IfRequestMadeAsAnonymous()
    {
        DittoDevice device = null;
        IOperationResult<DittoAttributeProperty> opGetResponse = new OperationResult<DittoAttributeProperty>();

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            //Act
            opGetResponse = await _managerDittoRouterAnonymousClient.GetThingAttributesByIdAsync(_tenantId, device.ThingId);

            //Assert
            opGetResponse.ShouldBeUnauthorized();
        }
        finally
        {
            await Handle_Rollback_Async(device);
        }
    }

    [Fact]
    public async Task GetThingAttributesById_ShouldReturn403_IfRequestMadeAsRegularClient()
    {
        DittoDevice device = null;
        IOperationResult<DittoAttributeProperty> opGetResponse = new OperationResult<DittoAttributeProperty>();

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            //Act
            opGetResponse = await _managerDittoRouterRegularClient.GetThingAttributesByIdAsync(_tenantId, device.ThingId);

            //Assert
            opGetResponse.ShouldBeForbidden();
        }
        finally
        {
            await Handle_Rollback_Async(device);
        }
    }

    [Fact]
    public async Task GetThingAttributesById_ShouldReturn200OK_IfRequestMadeAsRegularClient_WithPermission()
    {
        DittoDevice device = null;
        string parentKeycloakId = null;
        string keycloakId = null;
        string userId = string.Empty;
        var scope = string.Empty;
        IOperationResult<DittoAttributeProperty> opGetResponse = new OperationResult<DittoAttributeProperty>();

        try
        {
            //Arrange
            scope = Scopes.DevicesRead;
            var thingId = SeedDevices.GenerateThingId();
            var persistInKeykloak = true;
            userId = (await GetUserAsync(_regularUserConfig.Username)).Result!.Id;

            (device, parentKeycloakId, keycloakId) = await Setup_Thing_Async(thingId, persistInKeykloak: persistInKeykloak);

            await AddScopeToUserAndAssertAsync(userId, scope, keycloakId);

            //Act
            opGetResponse = await _managerDittoRouterRegularClient.GetThingAttributesByIdAsync(_tenantId, device.ThingId);

            //Assert
            opGetResponse.ShouldBeSuccess();
            AssertThingAttributesById(device, opGetResponse);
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
    public async Task GetThingAttributesById_ShouldReturnNotFound_IfRequestIsValid(string permission)
    {
        //Arrange
        IOperationResult<DittoAttributeProperty> opGetResponse = new OperationResult<DittoAttributeProperty>();
        var thingId = SeedDevices.GenerateThingId();

        //Act
        opGetResponse = permission == Permission.SuperAdmin
                ? await _managerDittoRouterSuperAdminClient.GetThingAttributesByIdAsync(_tenantId, thingId)
                : await _managerDittoRouterIotManagerClient.GetThingAttributesByIdAsync(_tenantId, thingId);

        //Assert
        opGetResponse.ShouldBeNotFoundInDitto();
    }

    [Fact]
    public async Task GetThingAttributesById_ShouldReturn403_IfRequestMadeAsRegularUser_And_DeviceDidNotExists()
    {
        //Arrange
        IOperationResult<DittoAttributeProperty> opGetResponse = new OperationResult<DittoAttributeProperty>();

        string thingId = SeedDevices.GenerateThingId();

        //Act
        opGetResponse = await _managerDittoRouterRegularClient.GetThingAttributesByIdAsync(_tenantId, thingId);

        //Assert
        opGetResponse.ShouldBeForbidden();
    }

    private static void AssertThingAttributesById(DittoDevice device, IOperationResult<DittoAttributeProperty> opGetResponse)
    {
        opGetResponse.Result!.Name.Should().Be(device.Attributes.Properties.Name);
        opGetResponse.Result!.Description.Should().Be(device.Attributes.Properties.Description);
        opGetResponse.Result!.DeviceType.Should().Be(device.Attributes.Properties.DeviceType);
        opGetResponse.Result!.Tags.Should().BeEquivalentTo(device.Attributes.Properties.Tags);
        opGetResponse.Result!.Groups.Should().BeEquivalentTo(device.Attributes.Properties.Groups);
        opGetResponse.Result!.MetricNames.Should().BeEquivalentTo(device.Attributes.Properties.MetricNames);
        opGetResponse.Result!.MetricsCount.Should().Be(device.Attributes.Properties.MetricsCount);
    }
}