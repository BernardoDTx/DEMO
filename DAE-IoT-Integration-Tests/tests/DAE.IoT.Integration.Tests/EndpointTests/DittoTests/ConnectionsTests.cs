using DAE.Authentication.Client.Resource;
using DAE.Authentication.Client.User;
using DAE.Authentication.Client.UserManager;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DAE.IoT.Integration.Tests.Configs;
using DAE.IoT.Integration.Tests.Entities.Resources;
using DTx.Base.Domain.Common;

namespace DAE.IoT.Integration.Tests.EndpointTests.DittoTests;

public class ConnectionsTests(
    IUnitOfWork unitofWork,
    RegularUserConfig regularUserConfig,
    IInfluxDBService influxService,
    IUserPermissionManager<KCTestHelperBase> userPermissionManager,
    IUserManager<UserManagerClient> userManager,
    IResourceManager<KCTestHelperBase> resourceClient,
    IDittoClient<DittoSuperAdminClient> dittoSuperAdminClient)
    : ApiCall(
        unitofWork,
        regularUserConfig,
        userPermissionManager,
        userManager,
        resourceClient,
        influxService,
        dittoSuperAdminClient)
{
    private readonly IDittoClient<DittoSuperAdminClient> _dittoSuperAdminClient = dittoSuperAdminClient;

    [Fact]
    public async Task DittoPolicyTest() {
        var policyId = "devices:global";

        var opResultGetPolicy = await _dittoSuperAdminClient.GetPolicyByIdAsync(policyId);

        Assert.True(opResultGetPolicy.IsSuccess, $"Failed to get policy. {opResultGetPolicy.Errors.FirstOrDefault()}");
    }

    [Fact]
    public async Task DittoConnectionsTest() {
        var connectionsCount = 2;

        var opResultGetConnections = await _dittoSuperAdminClient.GetConnectionsAsync();

        Assert.True(opResultGetConnections.IsSuccess, 
            $"Failed to get connections. {opResultGetConnections.Errors.FirstOrDefault()}");
        Assert.True(opResultGetConnections.Result!.Count == connectionsCount, 
            $"Expected {connectionsCount} connections to be returned. Actual connections: {opResultGetConnections.Result.Count}");
    }
}