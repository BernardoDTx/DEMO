using DTx.Base.WebApi.Endpoints.EndpointsMarker;
using R2U.IoT.ResourcesQueue.Constants;

namespace R2U.IoT.ResourcesQueue.Endpoints.EnqueueRebirthsEndpoints;


public class MapEnqueueRebirthsEndpoints : IEndpointGroupMarker
{
    public static RouteGroupBuilder? MapGroup(IEndpointRouteBuilder app)
        => app.MapGroup(string.Empty)
            .WithTags("Node rebirths")
            .WithDescription("Endpoints for enqueueing node rebirths")
            .WithSummary("Endpoints for enqueueing node rebirths")
            .RequireAuthorization(Policy.OnlyMicroServicesAndSuperAdmin);
}