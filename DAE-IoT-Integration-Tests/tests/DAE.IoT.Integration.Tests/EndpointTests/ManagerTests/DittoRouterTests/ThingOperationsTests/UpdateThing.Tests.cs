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

public class UpdateThingTests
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

    [Theory]
    [InlineData("attributes/properties/name", "DeviceNameWasUpdated", Permission.SuperAdmin)]
    [InlineData("attributes/properties/deviceType", "DeviceTypeWasUpdated", Permission.SuperAdmin)]
    [InlineData("attributes/properties/description", "DescriptionWasUpdated", Permission.SuperAdmin)]
    [InlineData("attributes/properties/tags", new[] { "tag1", "tag2" }, Permission.SuperAdmin)]
    [InlineData("attributes/properties/name", "DeviceNameWasUpdated", Permission.IotManager)]
    [InlineData("attributes/properties/deviceType", "DeviceTypeWasUpdated", Permission.IotManager)]
    [InlineData("attributes/properties/description", "DescriptionWasUpdated", Permission.IotManager)]
    [InlineData("attributes/properties/tags", new[] { "tag1", "tag2" }, Permission.IotManager)]
    public async Task UpdateThingByIdAsync_ShouldReturn200OK_IfRequestIsValid_WithPermissions(string path, object value, string permission)
    {
        DittoDevice device = null;
        IVoidOperationResult opUpdateResponse = new VoidOperationResult();
        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            // Act
            opUpdateResponse = permission == Permission.SuperAdmin
            ? await _managerDittoRouterSuperAdminClient.UpdateThingByIdAsync(_tenantId, device.ThingId, path, value)
            : await _managerDittoRouterIotManagerClient.UpdateThingByIdAsync(_tenantId, device.ThingId, path, value);

            await Task.Delay(Delay.dittoWriteDelay);

            //Assert
            opUpdateResponse.ShouldBeSuccess();

            var getThingOpResult = await _dittoSuperAdminClient.GetThingByIdAsync(device.ThingId);
            getThingOpResult.ShouldBeSuccess();

            var attributeName = path.Split('/').Last();
            attributeName = attributeName.First().ToString().ToUpper() + attributeName.Substring(1);

            var content = getThingOpResult.Result!.Attributes.Properties.GetType().GetProperty(attributeName)!.GetValue(getThingOpResult.Result!.Attributes.Properties);
            content.Should().BeEquivalentTo(value);
        }
        finally
        {
            // rollback
            await Handle_Rollback_Async(device);
        }
    }

    [Theory]
    [MemberData(nameof(UpdateReferencesThingTestData))]
    public async Task UpdateThingByIdAsync_ShouldReturn200OK_IfRequestIsValid_WithSuperAdminPermissions_ToUpdateReferences(string path, object value)
    {
        DittoDevice device = null;
        IVoidOperationResult opUpdateResponse = new VoidOperationResult();
        try
        {
            // Arrange
            var thingId = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(thingId);

            // Act
            opUpdateResponse = await _managerDittoRouterSuperAdminClient.UpdateThingByIdAsync(_tenantId, device.ThingId, path, value);

            await Task.Delay(Delay.dittoWriteDelay);

            // Assert
            opUpdateResponse.ShouldBeSuccess();

            var getThingOpResult = await _dittoSuperAdminClient.GetThingByIdAsync(device.ThingId);
            getThingOpResult.ShouldBeSuccess();

            var attributeName = path.Split('/').Last();
            attributeName = attributeName.First().ToString().ToUpper() + attributeName.Substring(1);

            var content = getThingOpResult.Result!.Attributes.GetType().GetProperty(attributeName)!.GetValue(getThingOpResult.Result!.Attributes);
            var contentDict = content.GetType().GetProperties().ToDictionary(p => p.Name.ToLower(), p => p.GetValue(content)?.ToString());

            var expectedDict = ((Dictionary<string, string>)value)
                .ToDictionary(kvp => kvp.Key.ToLower(), kvp => kvp.Value);
        }
        finally
        {
            // Rollback
            await Handle_Rollback_Async(device);
        }
    }

    [Theory]
    [MemberData(nameof(UpdateReferencesThingTestData))]
    public async Task UpdateThingByIdAsync_ShouldReturn403_IfRequestIsValid_WithIotManagerPermissions_ToUpdateReferences(string path, object value)
    {
        DittoDevice device = null;
        IVoidOperationResult opUpdateResponse = new VoidOperationResult();
        try
        {
            // Arrange
            var thingId = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(thingId);

            // Act
            opUpdateResponse = await _managerDittoRouterIotManagerClient.UpdateThingByIdAsync(_tenantId, device.ThingId, path, value);

            await Task.Delay(Delay.dittoWriteDelay);

            // Assert
            opUpdateResponse.ShouldBeForbiddenInManager(thingId);
        }
        finally
        {
            // Rollback
            await Handle_Rollback_Async(device);
        }
    }

    [Fact]
    public async Task UpdateThingByIdAsync_ShouldReturn200OK_IfRequestIsValid_UpdateAttributes()
    {
        DittoDevice device = null;
        IVoidOperationResult opUpdateResponse = new VoidOperationResult();

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);
            string path = "attributes";

            object value = new DittoAtributes(
                Properties: new DittoAttributeProperty(
                    Name: "deviceNameWasUpdated",
                    Description: "descriptionWasUpdated",
                    Tags: new List<string> { "tag1", "tag2" },
                    DeviceType: "deviceTypeWasUpdated",
                    Groups: new List<string> { "tenant" },
                    MetricNames: new List<string> { "Metting room switch", "Room temperature", "Light Dimming", "Temperature", "Wind Force", "Brightness" },
                    MetricsCount: 6,
                    ExtraProps: null
                ),
                Resource: device.Attributes.Resource,
                Protocol: device.Attributes.Protocol,
                ReferenceKeys: device.Attributes.ReferenceKeys,
                References: device.Attributes.References,
                HealthStatus: new HealthStatus(Healthy: true, UnhealthySince: null)
            );

            // Act
            opUpdateResponse = await _managerDittoRouterSuperAdminClient.UpdateThingByIdAsync(_tenantId, device.ThingId, path, value);

            await Task.Delay(Delay.dittoWriteDelay);

            //Assert
            opUpdateResponse.ShouldBeSuccess();

            var getThingOpResult = await _dittoSuperAdminClient.GetThingByIdAsync(device.ThingId);
            getThingOpResult.ShouldBeSuccess();
            getThingOpResult.Result!.Attributes.Should().BeEquivalentTo(value);
        }
        finally
        {
            // rollback
            await Handle_Rollback_Async(device);
        }
    }

    [Fact]
    public async Task UpdateThingByIdAsync_ShouldReturn200OK_IfRequestIsValid_UpdateParent()
    {
        DittoDevice device = null;
        IVoidOperationResult opUpdateResponse = new VoidOperationResult();
        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            string path = "attributes/references/parentId";
            string value = "devices:tenant:node1Updated";
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            // Act
            opUpdateResponse = await _managerDittoRouterSuperAdminClient.UpdateThingByIdAsync(_tenantId, device.ThingId, path, value);

            await Task.Delay(Delay.dittoWriteDelay);

            //Assert
            opUpdateResponse.ShouldBeSuccess();

            var getThingOpResult = await _dittoSuperAdminClient.GetThingByIdAsync(device.ThingId);
            getThingOpResult.ShouldBeSuccess();

            var attributeName = path.Split('/').Last();
            attributeName = char.ToUpper(attributeName[0]) + attributeName.Substring(1);
            getThingOpResult.Result!.Attributes.References.ParentId.Should().BeEquivalentTo(value);
        }
        finally
        {
            // rollback
            await Handle_Rollback_Async(device);
        }
    }

    [Fact]
    public async Task UpdateThingByIdAsync_ShouldReturn401_IfRequestMadeAsAnonymous()
    {
        DittoDevice device = null;
        string path = null;
        object value = null;
        IVoidOperationResult opUpdateResponse = new VoidOperationResult();
        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            // Act
            opUpdateResponse = await _managerDittoRouterAnonymousClient.UpdateThingByIdAsync(_tenantId, device.ThingId, path, value);

            await Task.Delay(Delay.dittoWriteDelay);

            //Assert
            opUpdateResponse.ShouldBeUnauthorized();
        }
        finally
        {
            // rollback
            await Handle_Rollback_Async(device);
        }
    }

    [Fact]
    public async Task UpdateThingByIdAsync_ShouldReturn403_IfRequestMadeAsRegularClient()
    {
        DittoDevice device = null;
        string path = null;
        object value = null;
        IVoidOperationResult opUpdateResponse = new VoidOperationResult();
        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (device, _, _) = await Setup_Thing_Async(nameDevice);

            //Act
            opUpdateResponse = await _managerDittoRouterRegularClient.UpdateThingByIdAsync(_tenantId, device.ThingId, path, value);

            await Task.Delay(Delay.dittoWriteDelay);

            //Assert
            opUpdateResponse.ShouldBeForbidden();
        }
        finally
        {
            // rollback
            await Handle_Rollback_Async(device);
        }
    }

    [Theory]
    [InlineData("attributes/properties/name", "DeviceNameWasUpdated")]
    [InlineData("attributes/properties/deviceType", "DeviceTypeWasUpdated")]
    [InlineData("attributes/properties/description", "DescriptionWasUpdated")]
    [InlineData("attributes/properties/tags", new[] { "tag1", "tag2" })]
    public async Task UpdateThingByIdAsync_ShouldReturnSuccess_IfRequestMadeWithPermissionsAsRegularClient(string path, object value)
    {
        DittoDevice device = null;
        string parentKeycloakId = null;
        string keycloakId = null;
        string userId = null;
        var scope = string.Empty;
        IVoidOperationResult opUpdateResponse = new VoidOperationResult();
        try
        {
            //Arrange
            scope = Scopes.DevicesUpdate;
            var nameDevice = SeedDevices.GenerateThingId();
            var persistInKeykloak = true;
            (device, parentKeycloakId, keycloakId) = await Setup_Thing_Async(nameDevice, persistInKeykloak: persistInKeykloak);
            userId = (await GetUserAsync(_regularUserConfig.Username)).Result!.Id;
            await AddScopeToUserAndAssertAsync(userId, scope, keycloakId);

            //Act
            opUpdateResponse = await _managerDittoRouterRegularClient.UpdateThingByIdAsync(_tenantId, device.ThingId, path, value);

            await Task.Delay(Delay.dittoWriteDelay);

            //Assert 
            opUpdateResponse.ShouldBeSuccess();

            var getThingOpResult = await _dittoSuperAdminClient.GetThingByIdAsync(device.ThingId);
            getThingOpResult.ShouldBeSuccess();

            var attributeName = path.Split('/').Last();
            attributeName = attributeName.First().ToString().ToUpper() + attributeName.Substring(1);

            var content = getThingOpResult.Result!.Attributes.Properties.GetType().GetProperty(attributeName)!.GetValue(getThingOpResult.Result!.Attributes.Properties);
            content.Should().BeEquivalentTo(value);
        }
        finally
        {
            // rollback
            await Handle_Rollback_Async(device, parentKeycloakId, keycloakId);
            await RemoveScopeToUserAndAssertAsync(userId, scope, keycloakId);
        }
    }

    [Theory]
    [InlineData("attributes/properties/name", "DeviceNameWasUpdated", Permission.SuperAdmin)]
    [InlineData("attributes/deviceType", "DeviceTypeWasUpdated", Permission.SuperAdmin)]
    [InlineData("attributes/description", "DescriptionWasUpdated", Permission.SuperAdmin)]
    [InlineData("attributes/tags", new[] { "tag1", "tag2" }, Permission.SuperAdmin)]
    [InlineData("attributes/properties/name", "DeviceNameWasUpdated", Permission.IotManager)]
    [InlineData("attributes/deviceType", "DeviceTypeWasUpdated", Permission.IotManager)]
    [InlineData("attributes/description", "DescriptionWasUpdated", Permission.IotManager)]
    [InlineData("attributes/tags", new[] { "tag1", "tag2" }, Permission.IotManager)]
    public async Task UpdateThingByIdAsync_ShouldReturnNotFound_IfDeviceDidNotExists(string path, object value, string permission)
    {
        //Arrange
        IVoidOperationResult opUpdateResponse = new VoidOperationResult();
        var thingId = SeedDevices.GenerateThingId();

        // Act
        opUpdateResponse = permission == Permission.SuperAdmin
        ? await _managerDittoRouterSuperAdminClient.UpdateThingByIdAsync(_tenantId, thingId, path, value)
        : await _managerDittoRouterIotManagerClient.UpdateThingByIdAsync(_tenantId, thingId, path, value);

        await Task.Delay(Delay.dittoWriteDelay);

        //Assert
        opUpdateResponse.ShouldBeNotFoundInManager();
    }

    [Theory]
    [InlineData("attributes/properties/name", "DeviceNameWasUpdated")]
    [InlineData("attributes/deviceType", "DeviceTypeWasUpdated")]
    public async Task UpdateThingByIdAsync_ShouldReturn403_IfRequestMadeAsRegularUser_And_DeviceDidNotExists(string path, object value)
    {
        //Arrange
        IVoidOperationResult opUpdateResponse = new VoidOperationResult();
        var thingId = SeedDevices.GenerateThingId();

        //Act
        opUpdateResponse = await _managerDittoRouterRegularClient.UpdateThingByIdAsync(_tenantId, thingId, path, value);

        //Assert
        opUpdateResponse.ShouldBeForbidden();
    }

    public static IEnumerable<object[]> UpdateReferencesThingTestData()
    {
        yield return new object[]
        {
        "attributes/references",
        new Dictionary<string, string>
        {
            { "group", "tenantUpdated" },
            { "node", "node1Updated" },
            { "parentId", "devices:tenant:node1Updated" }
        }
        };
    }
}