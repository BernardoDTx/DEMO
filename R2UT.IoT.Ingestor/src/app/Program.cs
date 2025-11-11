using DTx.Base.Common;
using Microsoft.Extensions.Hosting;
using DTx.Base.WebApi.Configs;

namespace R2UT.IoT.Ingestor;

internal class Program
{
    private static async Task Main(string[] args)
    {
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

        var configuration = builder.Configuration.BuildConfiguration<Program>(args);

        await builder.Services
            .AddBaseCommon(configuration)
            .AddDependenciesAsync(configuration, args);

        builder
            .Build()
            .Run();
    }
}