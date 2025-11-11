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
using FluentAssertions;
using Microsoft.Extensions.Options;

namespace DAE.IoT.Integration.Tests.EndpointTests.ManagerTests.DittoRouterTests.SearchOperationsTests;

public class GetSearchThingsTests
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
    [InlineData("filter=eq(attributes/references/group,'myassetgroup')", 3, Permission.SuperAdmin, true, false)]
    [InlineData("filter=like(attributes/properties/deviceType,'deviceTypeToTest')", 4, Permission.SuperAdmin, true, false)]
    [InlineData("option=sort(-thingId)", null, Permission.SuperAdmin, true, false)]
    [InlineData("", null, Permission.SuperAdmin, true, false)]
    [InlineData("filter=eq(attributes/references/group,'myassetgroup')", 3, Permission.IotManager, true, false)]
    [InlineData("filter=like(attributes/properties/deviceType,'deviceTypeToTest')", 4, Permission.IotManager, true, false)]
    [InlineData("option=sort(%2BthingId)", null, Permission.IotManager, true, false)]
    [InlineData("", null, Permission.IotManager, true, true)]
    [InlineData("", null, Permission.IotManager, false, false)]
    public async Task GetThingsSearchAsync_ShouldReturn200OK_IfRequestIsValid_And_WithPermissions(string searchParams, int? expectedCount, string permission, bool restrictFields, bool withoutFlag)
    {
        List<DittoDevice>? listDevice = null;
        DittoDevice? device = null;
        IOperationResult<List<DittoDevice>> opGetResponse = new OperationResult<List<DittoDevice>>();

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            (listDevice, device, _, _) = await CreateAllDevicesAsync(nameDevice);

            await Task.Delay(Delay.dittoWriteDelay);
            await Task.Delay(Delay.dittoWriteDelay);

            //Act
            var ignoreFlag = withoutFlag ? string.Empty : $"&restrictFields={restrictFields}";
            opGetResponse = permission == Permission.SuperAdmin
                ? await _managerDittoRouterSuperAdminClient.GetThingsSearchAsync(_tenantId, searchParams + ignoreFlag)
                : await _managerDittoRouterIotManagerClient.GetThingsSearchAsync(_tenantId, searchParams + ignoreFlag);

            //Assert
            opGetResponse.ShouldBeSuccess();
            if (expectedCount.HasValue)
            {
                opGetResponse.Result.Should().HaveCount(expectedCount.Value);
            }
            else
            {
                Assert.NotNull(opGetResponse.Result);

                foreach (var dittoDevice in listDevice)
                {
                    var item = opGetResponse.Result.FirstOrDefault(d => d.ThingId == dittoDevice.ThingId);
                    Assert.NotNull(item);
                    bool actualRestrictFields = withoutFlag || restrictFields;
                    DittoDeviceAssert.AssertDittoDevice(item, dittoDevice.ThingId, true, actualRestrictFields, device.PolicyId);
                }
            }
        }
        finally
        {
            await Handle_Rollback_Async(listDevice);
        }
    }

    [Fact]
    public async Task GetThingsSearchAsync_ShouldReturn401_IfRequestMadeAsAnonymous()
    {
        List<DittoDevice>? listDevice = null;
        DittoDevice device;
        IOperationResult<List<DittoDevice>> opGetResponse;

        try
        {
            //Arrange
            var nameDevice = SeedDevices.GenerateThingId();
            string searchParams = "filter=like(attributes/properties/deviceType,'deviceTypeToTest')";
            (listDevice, device, _, _) = await CreateAllDevicesAsync(nameDevice);

            await Task.Delay(Delay.dittoWriteDelay);

            //Act
            opGetResponse = await _managerDittoRouterAnonymousClient.GetThingsSearchAsync(_tenantId, searchParams);

            //Assert
            opGetResponse.ShouldBeUnauthorized();
        }
        finally
        {
            await Handle_Rollback_Async(listDevice);
        }
    }

    [Fact]
    public async Task GetThingsSearchAsync_ShouldReturnEmptyList_IfRequestMadeAsRegularClient_WithoutPermissions()
    {
        List<DittoDevice>? listDevice = null;
        DittoDevice device;
        IOperationResult<List<DittoDevice>> opGetResponse = new OperationResult<List<DittoDevice>>();

        try
        {
            //Arrange
            string searchParams = "filter=like(attributes/properties/deviceType,'deviceTypeToTest')";
            var nameDevice = SeedDevices.GenerateThingId();
            (listDevice, device, _, _) = await CreateAllDevicesAsync(nameDevice);

            await Task.Delay(Delay.dittoWriteDelay);

            //Act
            opGetResponse = await _managerDittoRouterRegularClient.GetThingsSearchAsync(_tenantId, searchParams);

            //Assert
            opGetResponse.ShouldBeSuccess();
            opGetResponse.Result.Should().BeEmpty();
        }
        finally
        {
            await Handle_Rollback_Async(listDevice);
        }
    }

    [Theory]
    [InlineData("filter=like(attributes/properties/deviceType,'deviceTypeToTest')", false)]
    [InlineData("filter=like(attributes/properties/deviceType,'deviceTypeToTest')&fields=thingId,attributes/resource,attributes/references/group,attributes/protocol", true)]
    public async Task GetThingsSearchAsync_ShouldReturn200OK_IfRequestMadeAsRegularClient_WithPermission(string searchParams, bool fieldsFilter)
    {
        List<DittoDevice>? listDevice = null;
        DittoDevice device;
        string? parentKeycloakId = null;
        string? keycloakId = null;
        string userId = string.Empty;
        var scope = string.Empty;
        IOperationResult<List<DittoDevice>> opGetResponse = new OperationResult<List<DittoDevice>>();

        try
        {
            //Arrange
            scope = Scopes.DevicesRead;
            var nameDevice = SeedDevices.GenerateThingId();
            var persistInKeykloak = true;
            userId = (await GetUserAsync(_regularUserConfig.Username)).Result!.Id;

            (listDevice, device, parentKeycloakId, keycloakId) = await CreateAllDevicesAsync(nameDevice, persistInKeykloak);

            await AddScopeToUserAndAssertAsync(userId, scope, keycloakId!);

            await Task.Delay(Delay.dittoWriteDelay);

            //Act
            opGetResponse = await _managerDittoRouterRegularClient.GetThingsSearchAsync(_tenantId, searchParams);

            //Assert
            opGetResponse.ShouldBeSuccess();
            Assert.NotNull(opGetResponse.Result);
            Assert.Single(opGetResponse.Result);

            var item = opGetResponse.Result.FirstOrDefault(d => d.ThingId == device.ThingId);
            Assert.NotNull(item);
            DittoDeviceAssert.AssertDittoDevice(item, device.ThingId, false, fieldsFilter: fieldsFilter);
        }
        finally
        {
            await Handle_Rollback_Async(listDevice, parentKeycloakId, keycloakId);
            await RemoveScopeToUserAndAssertAsync(userId, scope, keycloakId!);
        }
    }

    private async Task<(List<DittoDevice> listDevice, DittoDevice device, string? parentKeycloakId, string? keycloakId)> CreateAllDevicesAsync(string nameDevice, bool persistInKeykloak = false)
    {
        string nameDeviceTest1 = SeedDevices.GenerateThingId();
        string nameDeviceTest2 = SeedDevices.GenerateThingId();
        string nameDeviceTest3 = SeedDevices.GenerateThingId();
        string nameDeviceTest4 = SeedDevices.GenerateThingId();
        string deviceTypeTest = "deviceTypeToTest";
        string assetGroupTest = "myassetgroup";

        (var device, var parentKeycloakId, var keycloakId) = await Setup_Thing_Async(nameDevice, deviceType: deviceTypeTest, persistInKeykloak: persistInKeykloak);
        (var device1, _, _) = await Setup_Thing_Async(nameDeviceTest1, "node2", deviceTypeTest, assetGroupTest);
        (var device2, _, _) = await Setup_Thing_Async(nameDeviceTest2, "node3", deviceTypeTest, "tenant");
        (var device3, _, _) = await Setup_Thing_Async(nameDeviceTest3, "node4", "device", assetGroupTest);
        (var device4, _, _) = await Setup_Thing_Async(nameDeviceTest4, "node2", deviceTypeTest, assetGroupTest);

        var listDevice = new List<DittoDevice> { device, device1, device2, device3, device4 };
        return (listDevice, device, parentKeycloakId, keycloakId);
    }

    private async Task Handle_Rollback_Async(List<DittoDevice?> listDevice, string? parentResourceId = null, string? deviceResourceId = null)
    {
        if (listDevice != null)
        {
            foreach (var device in listDevice)
            {
                await _dittoSuperAdminClient.DeleteThingByIdAsync(device!.ThingId);
            }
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