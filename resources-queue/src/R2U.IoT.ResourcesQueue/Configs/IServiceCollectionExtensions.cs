using LazyCache;
using DTx.Base.Common;
using DAE.IoT.Ditto.Client;
using DTx.Base.Domain.Common;
using DTx.Base.Infrastructure;
using DAE.Authentication.Client;
using DTx.Base.Common.AuthHttpClient;
using DTx.Base.Infrastructure.Common;
using R2U.IoT.ResourcesQueue.Constants;
using Microsoft.AspNetCore.Authorization;
using R2U.IoT.ResourcesQueue.Jobs.Common;
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2U.IoT.ResourcesQueue.Auth.PublicKeys;
using R2U.IoT.ResourcesQueue.Auth.Policies.Handlers;
using R2U.IoT.ResourcesQueue.Jobs.ProcessRebirthsJob;
using R2U.IoT.ResourcesQueue.Jobs.ListenHealthyItemsJob;
using R2U.IoT.ResourcesQueue.Auth.PublicKeys.Interfaces;
using R2U.IoT.ResourcesQueue.Entities.Services.DittoServices;
using R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob;
using R2U.IoT.ResourcesQueue.Jobs.ProcessRebirthsJob.Interfaces;
using R2U.IoT.ResourcesQueue.Jobs.ListenHealthyItemsJob.Interfaces;
using R2U.IoT.ResourcesQueue.Entities.Services.DittoServices.Interfaces;
using R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob.Interfaces;

namespace R2U.IoT.ResourcesQueue.Configs;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddDependencyInjection(this IServiceCollection services, IConfiguration configuration)
    {
        var dittoSettings = DittoConfigurationExtensions.GetDittoBaseUrl(configuration);
        var connectionString = configuration.GetConnectionString(ConstantStrings.EFConnection) ??
            throw new ArgumentNullException(SectionExtensions.ConfigKeyNotFoundErrMsg(ConstantStrings.EFConnection));

        services
            .AddHostedService<EnqueueRebirthsJob>()
            .AddBaseCommon(configuration)
            .AddBaseInfrastructure(configuration, typeof(IServiceCollectionExtensions))
            .AddSingletonServices(connectionString)
            .AddHostedService<HealthyItemsListener>()
            .AddScopedServices(connectionString)
            .AddTransientServices(configuration)
            .AddCacheServices()
            .AddClientServices(configuration)
            .AddDittoClient<DittoSuperAdminClient>(dittoSettings.BaseUrl, x => x.GetRequiredService<AuthMessageHandler>(), dittoSettings.EndpointsPrefix);

        return services.AddConfigurationSections(configuration);
    }

    public static IServiceCollection AddConfigurationSections(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ProcessUnresponsiveItemsJobConfig>(configuration
            .GetSection(ProcessUnresponsiveItemsJobConfig.SectionName));

        services.Configure<ProcessInconsistentItemsJobConfig>(configuration
            .GetSection(ProcessInconsistentItemsJobConfig.SectionName));

        services.Configure<EnqueueRebirthsJobConfiguration>(configuration
            .GetSection(EnqueueRebirthsJobConfiguration.SectionName));

        services.Configure<DittoServiceSettings>(configuration
            .GetSection(DittoServiceSettings.SectionName));

        return services;
    }

    public static IServiceCollection AddSingletonServices(this IServiceCollection services, string connectionString)
    {
        var factory = new ResourcesQueueDbContextFactory(connectionString);

        services
            .AddScoped<EnqueueRebirthsJob>()
            .AddSingleton(ResourcesQueueAgent.Instance)
            .AddSingleton<INodeRebirthMonitor>(ResourcesQueueAgent.Instance)
            .AddSingleton<IUnresponsiveItemTracker>(ResourcesQueueAgent.Instance)
            .AddSingleton<IUnresponsiveItemManager>(ResourcesQueueAgent.Instance)
            .AddSingleton<Microsoft.EntityFrameworkCore.IDbContextFactory<ResourcesQueueDbContext>, ResourcesQueueDbContextFactory>(_ => factory)
            .AddSingleton<IAuthorizationHandler, OnlyMicroServicesAndSuperAdminHandler>();

        return services;
    }

    public static IServiceCollection AddScopedServices(this IServiceCollection services, string connectionString)
    {
        services
           .AddScoped<IFetchDevicesService, FetchDevicesService>()
           .AddScoped<IUnitOfWork, UnitOfWork<ResourcesQueueDbContext>>()
           .AddScoped<IDbContextFactory<ResourcesQueueDbContext>, ResourcesQueueDbContextFactory>(_ => new ResourcesQueueDbContextFactory(connectionString));

        return services;
    }

    public static IServiceCollection AddTransientServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<HttpClientHandler>();
        services.AddTransient(x => new AuthMessageHandler(
                new AuthTokenStrategy(TokenConfigurationExtensions.GetClientCredentialsTokenConfiguration(configuration)),
                x.GetRequiredService<HttpClientHandler>()));

        return services;
    }

    public static IServiceCollection AddCacheServices(this IServiceCollection services)
    {
        services.AddLazyCache();

        services.AddSingleton(PublicKeysRetriever.Instance);
        services.AddSingleton<IPublicKeysRetriever>(x =>
                   new CachedPublicKeysRetriever(x.GetRequiredService<PublicKeysRetriever>(), x.GetRequiredService<IAppCache>()));

        return services;
    }

    public static IServiceCollection AddClientServices(this IServiceCollection services, IConfiguration configuration)
    {
        string baseUrl = TokenConfigurationExtensions.GetGlobalConfigurationBaseUrl(configuration);

        string resourceManagerEndpoint = TokenConfigurationExtensions.GetGlobalConfigurationEndpoint(configuration);

        services.AddDAEAuthenticationClientResource<MarkResourceClient>();

        services.AddHttpClient(nameof(MarkResourceClient), client =>
        {
            client.BaseAddress = new Uri($"{baseUrl}{resourceManagerEndpoint}");
        })
        .ConfigurePrimaryHttpMessageHandler(x => x.GetRequiredService<AuthMessageHandler>());

        return services;
    }
}