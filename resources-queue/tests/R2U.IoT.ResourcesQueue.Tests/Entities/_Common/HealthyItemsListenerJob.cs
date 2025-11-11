using DTx.Base.Infrastructure.Common;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using R2U.IoT.ResourcesQueue.Configs;
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2U.IoT.ResourcesQueue.Jobs.ListenHealthyItemsJob;
using R2U.IoT.ResourcesQueue.Jobs.ListenHealthyItemsJob.Interfaces;
using R2U.IoT.ResourcesQueue.Tests.Entities.Common.Interfaces;

namespace R2U.IoT.ResourcesQueue.Tests.Entities.Common;

public class HealthyItemsListenerJob
(
    ILogger<HealthyItemsListenerJob> logger,
    IHttpClientFactory httpClientFactory,
    IUnresponsiveItemTracker unresponsiveItemTracker,
    IOptions<DittoServiceSettings> dittoServiceOptions,
    IDbContextFactory<ResourcesQueueDbContext> dbContextFactory
)
    : HealthyItemsListener(logger, httpClientFactory, unresponsiveItemTracker, dittoServiceOptions, dbContextFactory), IHealthyItemsListenerJob
{
    public async Task ExecuteAsync(CancellationToken ct)
    {
        await base.ExecuteAsync(ct);
    }
}