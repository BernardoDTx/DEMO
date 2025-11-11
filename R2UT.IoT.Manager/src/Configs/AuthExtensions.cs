using R2UT.IoT.Manager.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace R2UT.IoT.Manager.Configs;

internal static class AuthExtensions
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
        services.ConfigureOptions<ConfigureJwtBearerOptions>();

        services.AddAuthentication()
            .AddScheme<JwtBearerOptions, JwtBearerHandler>(
            JwtBearerDefaults.AuthenticationScheme,
            JwtBearerDefaults.AuthenticationScheme, null);

        return services;
    }

    public static IServiceCollection AddCustomKeycloakAuthorization(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthorization(options =>
        {
            //Add your custom requirements here
        });

        return services;
    }
}