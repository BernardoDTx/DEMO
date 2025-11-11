using DTx.Base.WebApi.Endpoints.EndpointsMarker;
using Hangfire;
using Microsoft.AspNetCore.Mvc;
using R2U.IoT.ResourcesQueue.Constants;
using R2U.IoT.ResourcesQueue.Entities.Services.QueueService.Interfaces;

namespace R2U.IoT.ResourcesQueue.Endpoints.KeycloakResourceEndpoints;

public class DeleteKeycloakResource : EndpointHelper
{
    public override string GetDescription() => "Delete keycloack Resource";

    public override Dictionary<int, Type?> GetProduces() =>
        Produces_400_401_404_ProblemDetails_200Ok_NoContent();

    public override string GetSummary() => "DeleteKeycloakResource";

    public override RouteHandlerBuilder MapMethod(RouteGroupBuilder group)
    {
        return group.MapDelete(
            "/{id}",
            (string id, [FromServices] IQueueService queueService) =>
            {
                BackgroundJob.Enqueue(() => queueService.EnqueueDeleteResourceActionAsync(id));

                return Results.Accepted();

            }).RequireAuthorization(Policy.OnlyMicroServicesAndSuperAdmin);
    }
}