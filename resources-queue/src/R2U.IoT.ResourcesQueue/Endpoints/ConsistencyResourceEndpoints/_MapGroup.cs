using DTx.Base.WebApi.Endpoints.EndpointsMarker;

namespace R2U.IoT.ResourcesQueue.Endpoints.ConsistencyResourceEndpoints;

public class MapConsistencyResource : IEndpointGroupMarker
{
    public static RouteGroupBuilder? MapGroup(IEndpointRouteBuilder app)
        => app.MapGroup("/resources/consistency")
            .WithTags("ConsistencyResources")
            .WithDescription("ResourcesQueue endpoints for devices consistency")
            .WithSummary("ResourcesQueue endpoints for devices consistency")
            .RequireAuthorization();
}