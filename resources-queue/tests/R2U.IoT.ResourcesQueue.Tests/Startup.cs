using DTx.Base.Common;
using DTx.Base.Common.Misc;
using DTx.Base.Domain.Common;
using DTx.Base.Infrastructure.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using R2U.IoT.ResourcesQueue.Auth;
using R2U.IoT.ResourcesQueue.Configs;
using R2U.IoT.ResourcesQueue.Constants;
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2U.IoT.ResourcesQueue.Entities.Services.DittoServices;
using R2U.IoT.ResourcesQueue.Entities.Services.DittoServices.Interfaces;
using R2U.IoT.ResourcesQueue.Entities.Services.QueueService;
using R2U.IoT.ResourcesQueue.Entities.Services.QueueService.Interfaces;
using R2U.IoT.ResourcesQueue.Jobs.Common;
using R2U.IoT.ResourcesQueue.Jobs.ListenHealthyItemsJob.Interfaces;
using R2U.IoT.ResourcesQueue.Jobs.ProcessInconsistentItemsJob;
using R2U.IoT.ResourcesQueue.Jobs.ProcessInconsistentItemsJob.Interfaces;
using R2U.IoT.ResourcesQueue.Jobs.ProcessQueueItemsJob;
using R2U.IoT.ResourcesQueue.Jobs.ProcessQueueItemsJob.Interfaces;
using R2U.IoT.ResourcesQueue.Jobs.ProcessRebirthsJob.Interfaces;
using R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob;
using R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob.Interfaces;
using R2U.IoT.ResourcesQueue.Tests.Configs;
using R2U.IoT.ResourcesQueue.Tests.Entities.Common.Interfaces;
using R2U.IoT.ResourcesQueue.Tests.Entities.Common;
using R2U.IoT.ResourcesQueue.Tests.Entities.Constants;

namespace R2U.IoT.ResourcesQueue.Tests;

public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

        var configuration = new ConfigurationBuilder()
            .AddEnvironmentVariables()
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{env}.json", optional: true)
            .Build();

        var settings = configuration.GetSection(ConstantStrings.ServiceCredentials).Get<Secrets>()!;
        var keyCloackBaseUrl = configuration
            .GetSettingsFrom<GlobalConfiguration, string>(x => x.BaseUrl)
            ?? throw new KeyNotFoundException(ConfigKeyNotFoundErrMsg(ConstantStrings.BaseUrl));

        var connectionString = configuration.GetConnectionString(ConstantStrings.EFConnection) ??
        throw new Exception(ConfigKeyNotFoundErrMsg(ConstantStrings.EFConnection));

        var resourceQueueBaseUrl = configuration.GetSection(ConstantStrings.ResourceQueueBaseUrl).Value! ??
        throw new Exception(ConfigKeyNotFoundErrMsg(ConstantStrings.ResourceQueueBaseUrl));

        var dittoConfiguration = configuration.GetSection(ConstantStrings.DittoConfiguration).Get<DittoConfiguration>()! ??
        throw new Exception(ConfigKeyNotFoundErrMsg(ConstantStrings.DittoConfiguration));

        var nodeRedSimulatorSettings = configuration.GetSection(ConstantStrings.NodeRedSimulatorSettings).Get<NodeRedSimulatorSettings>()! ??
        throw new Exception(ConfigKeyNotFoundErrMsg(ConstantStrings.NodeRedSimulatorSettings));

        services.AddBaseCommon(configuration);
        services.AddSingleton<IDbContextFactory<ResourcesQueueDbContext>, ResourcesQueueDbContextFactory>(_ => new ResourcesQueueDbContextFactory(connectionString));
        services.AddSingleton<IUnitOfWork, UnitOfWork<ResourcesQueueDbContext>>();
        services.ConfigureDependencyInjectionContainer(configuration);
        services.ConfigureHttpClients(settings, keyCloackBaseUrl, resourceQueueBaseUrl, dittoConfiguration, nodeRedSimulatorSettings);
        services.AddSingleton<IQueueService, QueueService>();
        services.AddScoped<IProcessQueueItemsJob, ProcessQueueItemsJob>();
        services.AddScoped<IProcessInconsistentItemsJob, ProcessInconsistentItemsJob>();
        services.AddScoped<IProcessUnresponsiveItemsJob, ProcessUnresponsiveItemsJob>();
        services.AddSingleton<IHealthyItemsListenerJob, HealthyItemsListenerJob>();
        services
            .AddSingleton(ResourcesQueueAgent.Instance)
            .AddSingleton<IUnresponsiveItemTracker>(ResourcesQueueAgent.Instance)
            .AddSingleton<IUnresponsiveItemManager>(ResourcesQueueAgent.Instance)
            .AddSingleton<INodeRebirthMonitor>(ResourcesQueueAgent.Instance);
        services.AddScoped<IFetchDevicesService, FetchDevicesService>();
        services.AddConfigurationSections(configuration);
    }

    private string ConfigKeyNotFoundErrMsg(string key)
    {
        return $"Unable to find the required configuration key \"{key}\" needed for configuring tests.";
    }
}