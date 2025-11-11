using DAE.Authentication.Common.Entities;
using DTx.Base.WebApi.Endpoints.EndpointsMarker;
using Hangfire;
using Microsoft.AspNetCore.Mvc;
using R2U.IoT.ResourcesQueue.Constants;
using R2U.IoT.ResourcesQueue.Entities.Services.QueueService.Interfaces;

namespace R2U.IoT.ResourcesQueue.Endpoints.KeycloakResourceEndpoints;

public class CreateKeycloakResource : EndpointHelper
{
    public override string GetDescription() => "Create Keycloak Resource";

    public override Dictionary<int, Type?> GetProduces() =>
        Produces_400_401_ProblemDetails_200Ok_NoContent();

    public override string GetSummary() => "CreateKeycloakResource";

    public override RouteHandlerBuilder MapMethod(RouteGroupBuilder group)
    {
        return group.MapPost(
            string.Empty,
            ([FromBody] ResourceParams resourceParams, [FromServices] IQueueService queueService) =>
            {
                BackgroundJob.Enqueue(() => queueService.EnqueueAddResourceActionAsync(resourceParams));
                
                return Results.Accepted();

            }).RequireAuthorization(Policy.OnlyMicroServicesAndSuperAdmin);
    }
}