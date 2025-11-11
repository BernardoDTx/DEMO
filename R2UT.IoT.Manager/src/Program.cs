using DTx.Base.Common;
using DTx.Base.WebApi;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Ocelot.Provider.Polly;
using R2UT.IoT.Manager.Configs;
using R2UT.IoT.Manager.Entities.Handlers;
using R2UT.IoT.Manager.Middlewares;

namespace R2UT.IoT.Manager;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

        builder.Configuration
            .AddJsonFile("webhooks.json")
            .AddJsonFile("ocelot.json")
            .AddJsonFile("appsettings.json")
            .AddJsonFile($"ocelot.{env}.json")
            .AddJsonFile($"webhooks.{env}.json", optional: true)
            .AddJsonFile($"appsettings.{env}.json", optional: true)
            .AddEnvironmentVariables();

        builder.Services.ConfigureHostingOptions();
        var configuration = builder.Configuration;

        builder.Services
            .AddBaseCommon(configuration)
            .AddDependencyInjection(configuration)
            .AddBaseWebApi(configuration, typeof(Program))
            .AddOcelot()
            .AddDelegatingHandler<ErrorHandler>()
            .AddDelegatingHandler<SearchHandler>()
            .AddDelegatingHandler<CommonHandler>()
            .AddDelegatingHandler<ThingsHandler>()
            .AddDelegatingHandler<AuthTokenHandler>()
            .AddDelegatingHandler<TimeseriesHistoryHandler>()
            .AddDelegatingHandler<TimeseriesAggregationHandler>()
            .AddDelegatingHandler<BulkCommandHandler>()
            .AddDelegatingHandler<AggregationHandler>()
            .AddDelegatingHandler<SendCommandsHandler>()
            .AddDelegatingHandler<SingleCommandHandler>()
            .AddDelegatingHandler<GetActionsInfoHandler>()
            .AddDelegatingHandler<BatchCommandHandler>()
            .AddDelegatingHandler<GetMetricsOrCommandsHandler>()
            .AddDelegatingHandler<OnlySuperAdminOrIoTManagerHandler>()
            .AddDelegatingHandler<FieldsRestrictHandler>()
            .AddDelegatingHandler<RealTimeUpdatesHandler>()
            .AddPolly();

        var app = builder.Build();

        app.MapWhen(context => context.Request.Path
            .Equals(HealthCheckEndpointKey), app => app
            .UseHealthChecks(HealthCheckEndpointKey));

        app
            .UseBaseWebApi<Program>(configuration)
            .UseAuthentication()
            .UseAuthorization();

        app
            .UseMiddleware<TenantIdentificationMiddleware>()
            .UseMiddleware<AuthenticationHandlerMiddleware>();

        await app.UseOcelot();

        app.Run();
    }
}
