using DTx.Base.WebApi.Endpoints.EndpointsMarker;

namespace R2U.IoT.ResourcesQueue.Endpoints.KeycloakResourceEndpoints;

public class MapKeycloakResource : IEndpointGroupMarker
{
    public static RouteGroupBuilder? MapGroup(IEndpointRouteBuilder app)
        => app.MapGroup("/resources/keycloak")
            .WithTags(nameof(ResourcesQueue))
            .WithDescription("ResourcesQueue endpoints for keycloak resources")
            .WithSummary("ResourcesQueue endpoints for keycloak resources")
            .RequireAuthorization();
}