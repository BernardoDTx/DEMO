using DTx.Base.WebApi.Endpoints.EndpointsMarker;
using Microsoft.AspNetCore.Mvc;
using R2U.IoT.ResourcesQueue.Constants;
using Hangfire;
using R2U.IoT.ResourcesQueue.Entities.Services.QueueService.Interfaces;

namespace R2U.IoT.ResourcesQueue.Endpoints.ConsistencyResourceEndpoints;

public class CreateConsistencyResource : EndpointHelper
{
    public override string GetDescription() => "Create Resource device consistency";

    public override Dictionary<int, Type?> GetProduces() =>
        Produces_400_401_ProblemDetails_200Ok_NoContent();

    public override string GetSummary() => "CreateConsistencyResource";

    public override RouteHandlerBuilder MapMethod(RouteGroupBuilder group)
    {
        return group.MapPost(
            "/{id}",
            (string id, [FromBody] DeviceConsistencyRequestBody deviceConsistencyRequestBody, [FromServices] IQueueService queueService) =>
            {
                BackgroundJob.Enqueue(() => queueService.EnqueueAddConsistencyResourceActionAsync(id, deviceConsistencyRequestBody));
                
                return Results.Accepted();

            }).RequireAuthorization(Policy.OnlyMicroServicesAndSuperAdmin);
    }
}