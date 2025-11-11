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
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2U.IoT.ResourcesQueue.Entities.Data.Enums;

namespace DAE.IoT.Integration.Tests.EndpointTests.DittoTests;

public class DeleteThingTests(
    IUnitOfWork unitofWork,
    RegularUserConfig regularUserConfig,
    IUserPermissionManager<KCTestHelperBase> userPermissionManager,
    IUserManager<UserManagerClient> userManager, 
    IResourceManager<KCTestHelperBase> resourceClient,
    IInfluxDBService influxService,
    IDittoClient<DittoSuperAdminClient> dittoSuperAdminClient,
    IDittoClient<DittoIotManagerClient> dittoIotManagerClient,
    IDittoClient<DittoRegularClient> dittoRegularClient
    )
    : ApiCall(unitofWork, regularUserConfig, userPermissionManager, userManager, resourceClient, influxService, dittoSuperAdminClient)
{
    private readonly IDittoClient<DittoSuperAdminClient> _dittoSuperAdminClient = dittoSuperAdminClient;
    private readonly IDittoClient<DittoIotManagerClient> _dittoIotManagerClient = dittoIotManagerClient;
    private readonly IDittoClient<DittoRegularClient> _dittoRegularClient = dittoRegularClient;
    private readonly string _operation = Operation.Delete;
    private readonly string _testType = TestType.Ditto;

    [Fact]
    public async Task DeleteThing_ShouldSuccess_IfRequestIsMadeBySuperAdmin()
    {
        IVoidOperationResult response = null!;
        DittoDevice deviceToAdd = null!;
        List<QueueItem> getDeviceOpResult = null!;

        try
        {
            //Arrange
            var thingId = SeedDevices.GenerateThingId();

            deviceToAdd = SeedDevices.DittoDeviceSeed(thingId);

            await InsertDittoDeviceAsync(deviceToAdd);

            //Act
            response = await _dittoSuperAdminClient.DeleteThingByIdAsync(deviceToAdd.ThingId);

            await Task.Delay(Delay.dittoWriteDelay);

            //Assert
            OperationResultExtensions.ShouldBeSuccess(response);

            getDeviceOpResult = await GetWhereAsync<QueueItem>(x => x.ThingId == deviceToAdd.ThingId);

            AssertDeletedNotProcessedQueueItem(getDeviceOpResult.FirstOrDefault());
        }
        finally
        {
            //Rollback
            if (response != null && response.IsSuccess != true)
            {
                await _dittoSuperAdminClient.DeleteThingByIdAsync(deviceToAdd.ThingId);
            }

            if (getDeviceOpResult != null && getDeviceOpResult.Count > 0)
            {
                await RollbackDatabaseAsync<QueueItem>(x => x.ThingId == deviceToAdd.ThingId);
            }
        }
    }

    [Fact]
    public async Task DeleteThing_ShouldFail_IfDittoDeviceDoesNotExist()
    {
        IVoidOperationResult response = null!;
        DittoDevice deviceToAdd = null!;

        try
        {
            //Arrange
            var thingId = SeedDevices.GenerateThingId();

            deviceToAdd = SeedDevices.DittoDeviceSeed(thingId);

            //Act
            response = await _dittoSuperAdminClient.DeleteThingByIdAsync(deviceToAdd.ThingId);

            await Task.Delay(Delay.dittoWriteDelay);

            //Assert
            OperationResultExtensions.ShouldBeNotFoundInDitto(response);

            var getDeviceOpResult = await GetWhereAsync<QueueItem>(x => x.ThingId == deviceToAdd.ThingId);

            Assert.Empty(getDeviceOpResult);
        }
        finally
        {
            //Rollback
            if (response != null)
            {
                await _dittoSuperAdminClient.DeleteThingByIdAsync(deviceToAdd.ThingId);
            }
        }
    }

    [Fact]
    public async Task DeleteThing_ShouldFail_IfRequestIsMadeByRegularUser()
    {
        DittoDevice deviceToAdd = null!;
        IVoidOperationResult response = null!;

        try
        {
            //Arrange
            var thingId = SeedDevices.GenerateThingId();

            deviceToAdd = SeedDevices.DittoDeviceSeed(thingId);

            await InsertDittoDeviceAsync(deviceToAdd);

            //Act
            response = await _dittoRegularClient.DeleteThingByIdAsync(deviceToAdd.ThingId);

            await Task.Delay(Delay.dittoWriteDelay);

            //Assert
            OperationResultExtensions.ShouldBeAuthenticationProviderUnavailable(response.Errors);
        }
        finally
        {
            //Rollback
            if (response != null)
            {
                await _dittoSuperAdminClient.DeleteThingByIdAsync(deviceToAdd.ThingId);
            }
        }
    }

    [Fact]
    public async Task DeleteThing_ShouldFail_IfRequestIsMadeByIotManager()
    {
        DittoDevice deviceToAdd = null!;
        IVoidOperationResult response = null!;

        try
        {
            //Arrange
            var thingId = SeedDevices.GenerateThingId();

            deviceToAdd = SeedDevices.DittoDeviceSeed(thingId);

            await InsertDittoDeviceAsync(deviceToAdd);

            //Act
            response = await _dittoIotManagerClient.DeleteThingByIdAsync(deviceToAdd.ThingId);

            await Task.Delay(Delay.dittoWriteDelay);

            //Assert
            OperationResultExtensions.ShouldBeForbiddenInDitto(response, deviceToAdd.ThingId);
        }
        finally
        {
            //Rollback
            if (response != null)
            {
                await _dittoSuperAdminClient.DeleteThingByIdAsync(deviceToAdd.ThingId);
            }
        }
    }

    private void AssertDeletedNotProcessedQueueItem(QueueItem actualQueueItem)
    {
        Assert.Equal(Actions.Delete, actualQueueItem.Action);
        Assert.Equal(ItemStatus.Unprocessed, actualQueueItem.ItemStatus);
        Assert.Equal(PriorityLevel.Low, actualQueueItem.Priority);
        Assert.Equal("{}", actualQueueItem.JsonData);
    }
}