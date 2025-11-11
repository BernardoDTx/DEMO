using Hangfire;
using Microsoft.AspNetCore.Mvc;
using R2U.IoT.ResourcesQueue.Constants;
using DTx.Base.WebApi.Endpoints.EndpointsMarker;
using R2U.IoT.ResourcesQueue.Jobs.ProcessRebirthsJob;

namespace R2U.IoT.ResourcesQueue.Endpoints.EnqueueRebirthsEndpoints;

public class EnqueueRebirthsEndpoint : EndpointHelper
{
    public override string GetDescription() => "Enqueue Rebirths";

    public override Dictionary<int, Type?> GetProduces() => new Dictionary<int, Type?>
    {
        { 202, null },
        { 401, typeof(ProblemDetails) },
        { 403, typeof(ProblemDetails) }
    };

    public override string GetSummary() => "EnqueueRebirths";

    public override RouteHandlerBuilder MapMethod(RouteGroupBuilder group)
    {
        return group.MapPost(
            "/send-node-rebirths",
            ([FromServices] EnqueueRebirthsJob enqueueRebirthsJob) =>
            {
                BackgroundJob.Enqueue(() => enqueueRebirthsJob.StartAsync(CancellationToken.None));

                return Results.Accepted();

            }).RequireAuthorization(Policy.OnlyMicroServicesAndSuperAdmin);
    }
}