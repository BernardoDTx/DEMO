using AggregateTaskGenerator.Configs;
using DAE.IoT.InfluxDB.Client;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DTx.Base.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AggregateTaskGenerator;

class Program
{
    static async Task Main(string[] args)
    {
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

        var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

        // Build configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{env}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var influxSettings = configuration.GetSettings<InfluxSettings>();

        var influxDbSettings = new InfluxDBSettings
        {
            Url = influxSettings.Url,
            Token = influxSettings.Token,
            Org = influxSettings.Org,
            Bucket = influxSettings.Bucket
        };

        // Add Services
        builder.Services
            .AddBaseCommon(configuration)
            .AddInfluxDBDependencies(influxDbSettings)
            .AddSingleton(influxSettings)
            .AddSingleton<App>();

        App app = builder.Services.BuildServiceProvider().GetRequiredService<App>();
        
        await app.Run();
    }
}
