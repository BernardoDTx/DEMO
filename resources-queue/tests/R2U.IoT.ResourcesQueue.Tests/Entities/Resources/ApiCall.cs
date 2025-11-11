using System.Linq.Expressions;
using System.Net.Http.Json;
using System.Text.Json;
using DAE.Authentication.Client.Resource;
using DAE.Authentication.Common;
using DAE.Authentication.Common.Entities;
using DTx.Base.Domain.Common;
using R2U.IoT.ResourcesQueue.Endpoints.ConsistencyResourceEndpoints;
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2U.IoT.ResourcesQueue.Entities.Data.Enums;
using R2U.IoT.ResourcesQueue.Tests.Configs;

namespace R2U.IoT.ResourcesQueue.Tests.Entities.Resources;

public abstract class ApiCall
(
    IUnitOfWork unitofWork,
    IResourceManager<KCTestHelperBase> resourceClient,
    IHttpClientFactory httpClientFactory
)
    : KCTestHelperBase(resourceClient)
{
    private readonly IUnitOfWork unitofWork = unitofWork;
    protected readonly HttpClient _queueHttpClient = httpClientFactory.CreateClient(nameof(QueueHttpClient));

    protected async Task RollbackDatabaseAsync<TEntity>(params Guid[] ids)
        where TEntity : BaseEntity<Guid>
    {
        var res = await unitofWork
            .Repository<TEntity>()
            .DeleteWhereAsync(x => ids.Contains(x.Id));

        Assert.True(res.IsSuccess, "Rollback failed");
    }

    protected async Task CleanQueueAsync()
    {
        var queueItems = await GetWhereAsync<QueueItem>(x => x.ItemStatus != ItemStatus.Processed);

        if (queueItems.Count == 0)
        {
            return;
        }

        var ids = queueItems.Select(x => x.Id).ToArray();

        await RollbackDatabaseAsync<QueueItem>(ids);
    }

    protected async Task<List<TEntity>> GetWhereAsync<TEntity>(Expression<Func<TEntity, bool>> expression)
        where TEntity : BaseEntity<Guid>
    {
        var opResult = await unitofWork.GetWhereAsync(expression, asNoTracking: true);
        Assert.True(opResult.IsSuccess, "Get Where failed");

        return opResult.Result!;
    }

    protected async Task<QueueItem> GetQueueItemAsync(string thingId, Actions? action = null)
    {
        var opGetQueueItem = await unitofWork.FindFirstAsync<QueueItem>(x => x.ThingId == thingId && (action == null || x.Action == action), asNoTracking: true);
        Assert.True(opGetQueueItem.IsSuccess);

        return opGetQueueItem.Result!;
    }

    protected async Task<QueueItem> GetQueueItemAsync(Guid id)
    {
        var opGetQueueItem = await unitofWork.FindFirstAsync<QueueItem>(x => x.Id == id, asNoTracking: true);
        Assert.True(opGetQueueItem.IsSuccess);

        return opGetQueueItem.Result!;
    }

    protected async Task<HttpResponseMessage> DeleteResourceFromQueueAsync(string thingId)
    {
        return await _queueHttpClient.DeleteAsync($"/resources/keycloak/{thingId}");
    }

    protected async Task<HttpResponseMessage> PostResourceToQueueAsync(Resource resource)
    {
        return await _queueHttpClient.PostAsJsonAsync("/resources/keycloak", resource);
    }

    protected async Task<HttpResponseMessage> PostInconsistentResourceToQueueAsync(string thingId, DeviceConsistencyRequestBody deviceConsistencyRequestBody)
    {
        return await _queueHttpClient.PostAsJsonAsync($"/resources/consistency/{thingId}", deviceConsistencyRequestBody);
    }

    protected async Task<QueueItem> InsertKeycloakQueueItemAsync(Resource resource, ItemStatus itemStatus, Actions action, PriorityLevel priority = PriorityLevel.Low, bool insertKeycloak = false)
    {
        var addOpResult = await unitofWork.AddAsync(new QueueItem
        {
            ItemStatus = itemStatus,
            Action = action,
            ThingId = resource.Name,
            Priority = (action == Actions.Delete) ? PriorityLevel.Low : priority,
            JsonData = (action == Actions.Delete) ? "{}" : JsonSerializer.Serialize(resource),
        });

        Assert.True(addOpResult.IsSuccess);

        if (insertKeycloak)
        {
            var operationResult = await CreateResourceAsync(resource);

            if (!operationResult.IsSuccess)
            {
                await RollbackDatabaseAsync<QueueItem>(addOpResult.Result!.Id);
            }

            Assert.True(operationResult.IsSuccess);
        }

        return addOpResult.Result!;
    }

    protected async Task<QueueItem> InsertKeycloakQueueItemAsync(string thingId, ItemStatus itemStatus, Actions action, PriorityLevel priority = PriorityLevel.Low)
    {
        var addOpResult = await unitofWork.AddAsync(new QueueItem
        {
            ItemStatus = itemStatus,
            Action = action,
            ThingId = thingId,
            Priority = (action == Actions.Delete) ? PriorityLevel.Low : priority,
            JsonData = "{}"
        });

        Assert.True(addOpResult.IsSuccess);

        return addOpResult.Result!;
    }

    protected async Task<QueueItem> InsertInconsistentQueueItemAsync(string thingId, ItemStatus itemStatus, Metric? metric = null, PriorityLevel priority = PriorityLevel.Low, int retries = 0)
    {
        var addOpResult = await unitofWork.AddAsync(new QueueItem
        {
            ItemStatus = itemStatus,
            Action = Actions.DeviceInconsistency,
            ThingId = thingId,
            Priority = priority,
            JsonData = (metric == null) ? "{}" : JsonSerializer.Serialize(metric),
            Retries = retries
        });

        Assert.True(addOpResult.IsSuccess);

        return addOpResult.Result!;
    }

    protected async Task<QueueItem> InsertUnresponsiveQueueItemAsync(string thingId, ItemStatus itemStatus, Metric? metric = null, PriorityLevel priority = PriorityLevel.Low, int retries = 1)
    {
        var addOpResult = await unitofWork.AddAsync(new QueueItem
        {
            ItemStatus = itemStatus,
            Action = Actions.DeviceUnresponsive,
            ThingId = thingId,
            Priority = priority,
            JsonData = (metric == null) ? "{}" : JsonSerializer.Serialize(metric),
            Retries = retries
        });

        Assert.True(addOpResult.IsSuccess);

        return addOpResult.Result!;
    }

    protected async Task<QueueItem> InsertHealthyQueueItemAsync(string thingId)
    {
        var addOpResult = await unitofWork.AddAsync(new QueueItem
        {
            ItemStatus = ItemStatus.Processed,
            Action = Actions.DeviceHealthy,
            ThingId = thingId,
            Priority = PriorityLevel.Low,
            Retries = 0,
        });

        Assert.True(addOpResult.IsSuccess);

        return addOpResult.Result!;
    }
}