using DTx.Base.Common;
using DTx.Base.WebApi;
using DTx.Base.WebApi.Configs;
using R2U.IoT.ResourcesQueue.Configs;

namespace R2U.IoT.ResourcesQueue;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var configuration = builder.Configuration.BuildConfiguration<Program>(args);

        await builder.Services
            .AddBaseCommon(configuration)
            .AddApplicationDbContextAsync(configuration, args);

        builder.Services
            .AddDependencyInjection(configuration)
            .AddBaseWebApi(configuration,
                typeof(Program))
            .AddKeycloak(configuration);

        builder.Services
            .AddHangfire(configuration);

        var app = builder.Build();

        app.AddHangfireDashboard();

        app.UseRecurrentJobs(configuration);

        app
            .UseBaseWebApi(configuration, typeof(Program))
            .UseRouting()
            .UseAuthentication()
            .UseAuthorization();

        app.Run();
    }
}