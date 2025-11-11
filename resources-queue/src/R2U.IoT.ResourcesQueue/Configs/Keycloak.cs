using Microsoft.AspNetCore.Authentication.JwtBearer;
using R2U.IoT.ResourcesQueue.Auth;
using R2U.IoT.ResourcesQueue.Auth.Policies.Requirements;
using R2U.IoT.ResourcesQueue.Constants;

namespace R2U.IoT.ResourcesQueue.Configs;

internal static class Keycloak
{
    public static IServiceCollection AddKeycloak(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddCustomKeycloakAuthentication(configuration)
            .AddCustomKeycloakAuthorization(configuration);

        return services;
    }

    public static IServiceCollection AddCustomKeycloakAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication()
            .AddScheme<JwtBearerOptions, JwtBearerHandler>(
            JwtBearerDefaults.AuthenticationScheme,
            JwtBearerDefaults.AuthenticationScheme, null);

        services.ConfigureOptions<ConfigureJwtBearerOptions>();

        return services;
    }

    public static IServiceCollection AddCustomKeycloakAuthorization(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(Policy.OnlyMicroServicesAndSuperAdmin, policy =>
            {
                policy.Requirements.Add(new OnlyMicroServicesAndSuperAdminRequirement());
            });
        });

        return services;
    }
}