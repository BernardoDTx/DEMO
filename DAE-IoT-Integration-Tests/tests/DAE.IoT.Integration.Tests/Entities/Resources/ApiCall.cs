using System.Linq.Expressions;
using DAE.Authentication.Client.Resource;
using DAE.Authentication.Client.User;
using DAE.Authentication.Client.UserManager;
using DAE.Authentication.Common.Entities;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DAE.IoT.Integration.Tests.Configs;
using DAE.IoT.Integration.Tests.Constants;
using DTx.Base.Domain.Common;

namespace DAE.IoT.Integration.Tests.Entities.Resources;

public abstract class ApiCall
(
    IUnitOfWork unitofWork,
    RegularUserConfig regularUserConfig,
    IUserPermissionManager<KCTestHelperBase> userPermissionManager,
    IUserManager<UserManagerClient> userManager,
    IResourceManager<KCTestHelperBase> resourceClient,
    IInfluxDBService influxService,
    IDittoClient<DittoSuperAdminClient> dittoSuperAdminClient
)
    : KCTestHelperBase(regularUserConfig, userPermissionManager, userManager, resourceClient)
{
    private readonly IUnitOfWork unitofWork = unitofWork;
    private readonly IDittoClient<DittoSuperAdminClient> _dittoSuperAdminClient = dittoSuperAdminClient;
    private readonly IInfluxDBService _influxService = influxService;

    protected async Task RollbackDatabaseAsync<TEntity>(params Guid[] ids)
        where TEntity : BaseEntity<Guid>
    {
        var res = await unitofWork
            .Repository<TEntity>()
            .DeleteWhereAsync(x => ids.Contains(x.Id));

        Assert.True(res.IsSuccess, "Rollback failed");
    }

    protected async Task RollbackDatabaseAsync<TEntity>(Expression<Func<TEntity, bool>> expression)
        where TEntity : BaseEntity<Guid>
    {
        var res = await unitofWork
            .Repository<TEntity>()
            .DeleteWhereAsync(expression);

        Assert.True(res.IsSuccess, "Rollback failed");
    }

    protected async Task<List<TEntity>> GetWhereAsync<TEntity>(Expression<Func<TEntity, bool>> expression)
        where TEntity : BaseEntity<Guid>
    {
        var opResult = await unitofWork
        .Repository<TEntity>().GetWhereAsync(expression);
        Assert.True(opResult.IsSuccess, "Get Where failed");

        return opResult.Result!;
    }

    public async Task<(DittoDevice device, string? parentKeycloakId, string? keycloakId)> Setup_Thing_Async(string thingId, string node = "node1", string deviceType = "device", string assetgroup = "assetgroup", bool persistInKeykloak = false)
    {
        var resource = new Resource();
        var deviceResource = new Resource();
        DittoDevice device;

        if (persistInKeykloak == true)
        {
            resource = SeedResources.NodeResource();

            deviceResource = SeedResources.DeviceResource(thingId, resource!.Name, resource.Id);

            var name = resource.Name.Split(":")[2];

            device = SeedDevices.DittoDeviceSeed(thingId, name, deviceType: deviceType, resourceId: deviceResource.Id);
        }
        else
        {
            device = SeedDevices.DittoDeviceSeed(thingId, node, deviceType, assetgroup, resourceId: deviceResource.Id);
        }

        await InsertDittoDeviceAsync(device, persistInKeykloak, deviceResource, resource);

        return (device, resource.Id, deviceResource.Id);
    }

    protected async Task InsertDittoDeviceAsync(DittoDevice dittodDevice, bool insertKeycloak = false, Resource? deviceResource = null, Resource? parentResource = null)
    {
        string[] ids = [];
        try
        {
            if (insertKeycloak)
            {
                var operationResult = await CreateResourceAsync(parentResource!);
                Assert.True(operationResult.IsSuccess);

                ids = [parentResource!.Id];

                var operationResultDevice = await CreateResourceAsync(deviceResource!);
                Assert.True(operationResult.IsSuccess);

                ids = [parentResource.Id, deviceResource!.Id];
            }

            var addOpResult = await _dittoSuperAdminClient.PutThingAsync(dittodDevice);

            Assert.True(addOpResult.IsSuccess);

            await Task.Delay(Delay.dittoWriteDelay);
        }
        catch (Exception ex)
        {
            await RollbackResourcesKeycloakAsync(ids);
            throw new Exception($"Insert Ditto Device failed: {dittodDevice.ThingId}; {ex.Message}");
        }
    }

    public async Task Handle_Rollback_Async(DittoDevice? device, string? parentResourceId = null, string? deviceResourceId = null)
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
    
    public async Task<string?> Setup_ThingInflux_Async(InsertDeviceParams insParams, string nameDevice, bool persistInKeykloak = false)
    {
        var deviceResource = new Resource();

        if (persistInKeykloak == true)
        {
            deviceResource = SeedResources.DeviceResourceTimeseries(nameDevice, insParams.NodeId, insParams.AssetGroup);
        }

        await CreateResourcesAndInsertMetric(insParams, persistInKeykloak, deviceResource);

        return deviceResource.Id;
    }

    public async Task<(string? parentKeycloakId, string? keycloakId)> Setup_AssetGroupInflux_Async(InsertDeviceParams insParams, bool persistInKeykloak = false)
    {
        var parentAssetGroupResource = new Resource();

        var assetGroupResource = new Resource();

        if (persistInKeykloak == true)
        {
            string assetgroupName = insParams.AssetGroup;
            string parentName = assetgroupName[..assetgroupName.LastIndexOf(":")];
            parentAssetGroupResource = SeedResources.ParentAssetGroupResource(parentName);

            assetGroupResource = SeedResources.AssetGroupResource(assetgroupName, parentAssetGroupResource.Id, parentName);
        }

        await CreateResourcesAndInsertMetric(insParams, persistInKeykloak, assetGroupResource, parentAssetGroupResource);

        return (assetGroupResource.Id, parentAssetGroupResource.Id);
    }

    protected async Task CreateResourcesAndInsertMetric(InsertDeviceParams insParams, bool insertKeycloak = false, Resource? childResource = null, Resource? parentResource = null)
    {
        string[] ids = [];
        try
        {
            if (insertKeycloak)
            {
                if(parentResource != null)
                {
                    var operationResult = await CreateResourceAsync(parentResource!);
                    Assert.True(operationResult.IsSuccess);

                    ids = [parentResource!.Id];
                }

                if(childResource != null)
                {
                    var operationResultChild = await CreateResourceAsync(childResource!);
                    Assert.True(operationResultChild.IsSuccess);
    
                    ids = [.. new[] { parentResource?.Id, childResource?.Id }.Where(id => id != null).Select(id => id!)];  
                }
            }

            var insertOpResult = await _influxService.InsertDeviceMetricAsync(insParams);

            Assert.True(insertOpResult.IsSuccess);
        }
        catch (Exception ex)
        {
            await RollbackResourcesKeycloakAsync(ids);
            throw new Exception("Insert Influx Metric or Creating Resources failed.", ex);
        }
    }
}