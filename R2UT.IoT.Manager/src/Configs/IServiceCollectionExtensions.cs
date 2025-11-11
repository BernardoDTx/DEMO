using FluentValidation;
using Dae.Vault.Client;
using R2UT.IoT.Manager.Auth;
using DAE.Authentication.Client;
using R2UT.IoT.Manager.Constants;
using DTx.Base.Common.AuthHttpClient;
using System.IdentityModel.Tokens.Jwt;
using R2UT.IoT.Manager.Entities.Common;
using R2UT.IoT.Manager.Entities.Events;
using R2UT.IoT.Manager.Entities.WebHooks;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using R2UT.IoT.Manager.Entities.Events.Interfaces;
using R2UT.IoT.Manager.Entities.WebHooks.Interfaces;
using R2UT.IoT.Manager.Entities.CachedObjects.Ditto;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants;
using R2UT.IoT.Manager.Entities.CachedObjects.InfluxDB;
using R2UT.IoT.Manager.Entities.CachedObjects.PublicKeys;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using R2UT.IoT.Manager.Entities.CachedObjects.Ditto.Interfaces;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants.Interfaces;
using R2UT.IoT.Manager.Entities.CachedObjects.InfluxDB.Interfaces;
using R2UT.IoT.Manager.Entities.CachedObjects.PublicKeys.Interfaces;
using DAE.Authentication.Common.Interfaces;

namespace R2UT.IoT.Manager.Configs;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddDependencyInjection(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddScopedServices()
            .AddCachedServices()
            .AddKeycloak(configuration)
            .AddClientServices(configuration)
            .AddSingletonServices(configuration)
            .AddTransientServices(configuration)
            .ConfigureOptions(configuration)
            .AddVaultClient(configuration,
                configuration.GetTokenConfiguration(),
                configuration.GetVaultUrl())
            .AddTenantManagerHttpClient(configuration)
            .AddDittoProxyHttpClient(configuration)
            .AddWebhookSenderHttpClient(configuration)
            .AddSSEHttpClient()
            .AddDAEAuthenticationClientCheckPermissionsWithUserIdHttpClient(configuration);

    public static IServiceCollection AddCachedServices(this IServiceCollection services)
    {
        var dynamicDittoProvider = DittoServiceProvider.CreateInstance();
        var dynamicInfluxDbProvider = InfluxDBServiceProvider.CreateInstance();

        services
            .AddLazyCache()
            .AddSingleton(PublicKeysRetriever.Instance)
            .AddSingleton<IPublicKeysRetriever, CachedPublicKeysRetriever>()
            .AddSingleton<TenantsStore>()
            .AddSingleton<ITenantsStore, CachedTenantsStore>()
            .AddSingleton<DittoSettingsStore>()
            .AddSingleton<IDittoSettingsStore, CachedDittoSettingsStore>()
            .AddSingleton<InfluxDBSettingsStore>()
            .AddSingleton<IInfluxDBSettingsStore, CachedInfluxDBSettingsStore>()
            .AddSingleton<IWebhookSender, WebhookSender>()
            .AddSingleton<IEventSubscriber, EventSubscriber>()
            .AddValidatorsFromAssemblyContaining<InfluxHistoryParams>(ServiceLifetime.Singleton)
            .AddSingleton<InfluxDBServiceProvider>(dynamicInfluxDbProvider)
            .AddSingleton<DittoServiceProvider>(dynamicDittoProvider)
            .AddSingleton<NotifyEventHandler<dynamic>>(sp =>
            {
                var subscriber = sp.GetRequiredService<IEventSubscriber>();
                return subscriber.OnActionTracked;
            });

        return services;
    }

    public static IServiceCollection AddClientServices(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddDAEAuthenticationClientResource<AuthServerClientProvider>()
            .AddDAEAuthenticationClientCheckPermissions<AuthServerProvider>() // usa o do token do user
            .AddDAEAuthenticationClientCheckPermissions<AuthServerClientProvider>(); //  usa o do token do cliente

    public static IServiceCollection ConfigureOptions(this IServiceCollection services, IConfiguration configuration) =>
        services
            .Configure<TenantManagerSettings>(configuration.GetSection(TenantManagerSettings.SectionName))
            .Configure<List<WebhookSettings>>(configuration.GetSection(nameof(WebhookSettings)))
            .Configure<ServiceCredentials>(configuration.GetSection(nameof(ServiceCredentials)))
            .Configure<GlobalConfiguration>(configuration.GetSection(nameof(GlobalConfiguration)));

    public static IServiceCollection AddScopedServices(this IServiceCollection services) =>
        services
            .AddScoped<IGetCurrentTenantUsingRequestContext, GetCurrentTenant>()
            .AddScoped<IGetUserBearerToken, UserAuthBearerToken>()
            .AddScoped<IGetInfluxDBSettings, GetInfluxDBSettings>()
            .AddScoped<IGetDittoSettings, GetDittoSettings>();


    public static IServiceCollection AddSingletonServices(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddSingleton<JwtSecurityTokenHandler>()
            .AddSingleton<IGetUserBearerToken, UserAuthBearerToken>();

    public static IServiceCollection AddTransientServices(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddTransient<AuthTokenHandler>()
            .AddTransient<FetchDevicesHandler>()
            .AddTransient<CommandValidationHandler>()
            .AddTransient(_ => new HttpClientHandler())
            .AddTransient(x => new UserBearerTokenHandler(x.GetRequiredService<IGetUserBearerToken>(), x.GetRequiredService<HttpClientHandler>()))
            .AddTransient(x => new AuthMessageHandler(new AuthTokenStrategy(configuration.GetTokenConfiguration()), x.GetRequiredService<HttpClientHandler>()));

    public static void ConfigureHostingOptions(this IServiceCollection services)
    {
        services.Configure<KestrelServerOptions>(options =>
        {
            options.AllowSynchronousIO = true;
            options.Limits.MinResponseDataRate = null;
            options.Limits.MaxResponseBufferSize = null;
            options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(5);
            options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(10);
        });

        services.Configure<IISServerOptions>(options =>
        {
            options.AllowSynchronousIO = true;
        });
    }
}