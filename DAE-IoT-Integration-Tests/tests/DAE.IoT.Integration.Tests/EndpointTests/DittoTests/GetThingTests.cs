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
using DTx.Base.Common.OperationResultBase;
using DTx.Base.Domain.Common;

namespace DAE.IoT.Integration.Tests.EndpointTests.DittoTests;

public class GetThingTests(
    IUnitOfWork unitofWork,
    RegularUserConfig regularUserConfig,
    IInfluxDBService influxDBService,
    IUserPermissionManager<KCTestHelperBase> userPermissionManager,
    IUserManager<UserManagerClient> userManager,
    IResourceManager<KCTestHelperBase> resourceClient,
    IDittoClient<DittoSuperAdminClient> dittoSuperAdminClient,
    IDittoClient<DittoIotManagerClient> dittoIotManagerClient,
    IDittoClient<DittoRegularClient> dittoRegularClient,
    IDittoClient<DittoAnonymousClient> dittoAnonymousClient)
    : ApiCall(
        unitofWork,
        regularUserConfig,
        userPermissionManager,
        userManager,
        resourceClient,
        influxDBService,
        dittoSuperAdminClient)
{
    private readonly IDittoClient<DittoSuperAdminClient> _dittoSuperAdminClient = dittoSuperAdminClient;
    private readonly IDittoClient<DittoAnonymousClient> _dittoAnonymousClient = dittoAnonymousClient;
    private readonly IDittoClient<DittoIotManagerClient> _dittoIotManager = dittoIotManagerClient;
    private readonly IDittoClient<DittoRegularClient> _dittoRegularClient = dittoRegularClient;

    [Fact]
    public async Task GetThingById_ShouldBeSuccess_IfRequestIsMadeBySuperAdmin()
    {
        DittoDevice deviceToAdd = null!;
        IOperationResult<DittoDevice>? getThingOpResult = null;
        try
        {
            //Arrange
            var deviceName = SeedDevices.GenerateThingId();

            deviceToAdd = SeedDevices.DittoDeviceSeed(deviceName);

            await InsertDittoDeviceAsync(deviceToAdd);

            //Act
            getThingOpResult = await _dittoSuperAdminClient.GetThingByIdAsync(deviceToAdd.ThingId);

            //Assert
            OperationResultExtensions.ShouldBeSuccess(getThingOpResult);
        }
        finally
        {
            if (getThingOpResult != null)
            {
                await _dittoSuperAdminClient.DeleteThingByIdAsync(deviceToAdd.ThingId);
            }
        }
    }

    [Fact]
    public async Task GetThingById_ShouldBeSucess_IfRequestIsMadeByIotManager()
    {
        DittoDevice deviceToAdd = null!;
        IOperationResult<DittoDevice>? getThingOpResult = null;
        try
        {
            //Arrange
            var deviceName = SeedDevices.GenerateThingId();

            deviceToAdd = SeedDevices.DittoDeviceSeed(deviceName);

            await InsertDittoDeviceAsync(deviceToAdd);

            //Act
            getThingOpResult = await _dittoIotManager.GetThingByIdAsync(deviceToAdd.ThingId);

            //Assert
            OperationResultExtensions.ShouldBeSuccess(getThingOpResult);
        }
        finally
        {
            if (getThingOpResult != null)
            {
                await _dittoSuperAdminClient.DeleteThingByIdAsync(deviceToAdd.ThingId);
            }
        }
    }

    [Fact]
    public async Task GetThingById_ShouldFail_IfRequestIsMadeByRegularClient()
    {
        DittoDevice deviceToAdd = null!;
        IOperationResult<DittoDevice>? getThingOpResult = null;
        try
        {
            //Arrange
            var deviceName = SeedDevices.GenerateThingId();

            deviceToAdd = SeedDevices.DittoDeviceSeed(deviceName);

            await InsertDittoDeviceAsync(deviceToAdd);

            //Act
            getThingOpResult = await _dittoRegularClient.GetThingByIdAsync(deviceToAdd.ThingId);

            //Assert
            OperationResultExtensions.ShouldBeAuthenticationProviderUnavailable(getThingOpResult.Errors);
        }
        finally
        {
            if (getThingOpResult != null)
            {
                await _dittoSuperAdminClient.DeleteThingByIdAsync(deviceToAdd.ThingId);
            }
        }
    }

    [Fact]
    public async Task GetThingById_ShouldFail_IfRequestIsMadeByAnonymousClient()
    {
        DittoDevice deviceToAdd = null!;
        IOperationResult<DittoDevice>? getThingOpResult = null;
        try
        {
            //Arrange
            var deviceName = SeedDevices.GenerateThingId();

            deviceToAdd = SeedDevices.DittoDeviceSeed(deviceName);

            await InsertDittoDeviceAsync(deviceToAdd);

            //Act
            getThingOpResult = await _dittoAnonymousClient.GetThingByIdAsync(deviceToAdd.ThingId);

            //Assert
            OperationResultExtensions.ShouldBeUnauthorizedInDitto(getThingOpResult);
        }
        finally
        {
            if (getThingOpResult != null)
            {
                await _dittoSuperAdminClient.DeleteThingByIdAsync(deviceToAdd.ThingId);
            }
        }
    }
}