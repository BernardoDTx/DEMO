using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;
using DAE.IoT.InfluxDB.Client;
using DTx.Base.ApplyMigrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MQTTnet;
using R2UT.IoT.Ingestor.Configs;
using R2UT.IoT.Ingestor.Entities.Data;
using R2UT.IoT.Ingestor.Entities.Processors;
using R2UT.IoT.Ingestor.Entities.Repositories;
using R2UT.IoT.Ingestor.Entities.Services.SendRebirthsServices;
using R2UT.IoT.Ingestor.Entities.Services.SendRebirthsServices.Interfaces;
using R2UT.IoT.Ingestor.Entities.SparkplugApp.Publishers;
using R2UT.IoT.Ingestor.Entities.SparkplugApp.Subscribers;
using R2UT.IoT.Ingestor.Entities.SparkplugApp.Subscribers.Interfaces;
using R2UT.SparkplugNet.Core;
using R2UT.SparkplugNet.Core.Application;
using R2UT.SparkplugNet.Core.Enumerations;
using R2UT.SparkplugNet.Core.Interfaces;
using R2UT.SparkplugNet.VersionB.Data;

namespace R2UT.IoT.Ingestor;

public static class DependencyInjection
{
    private const string ConnectionStringName = "R2U_EFConnection";

    public static async Task<IServiceCollection> AddDependenciesAsync(this IServiceCollection services, IConfiguration configuration, string[] args)
    {
        await services
            .AddHostedService<InfluxDBMetricsFlusher>()
            .AddHostedService<ClearStorageAndSendRebirthsOnStartup>()
            .AddChannelDependency()
            .AddSparkplugNETDependenciesAsync(configuration);

        await services
            .AddInfluxDBDependencies(await configuration.GetInfluxDBSettingsAsync()!)
            .AddSingleton<ISendRebirthsService, SendRebirthsService>()
            .AddResourcesQueueHttpClient(configuration.GetTokenConfiguration(), configuration.GetBaseUrl())
            .Configure<ResourcesQueueEndpoints>(configuration.GetSection(ResourcesQueueEndpoints.SectionName))
            .ConfigureDBContextAsync(configuration, args);

        RebirthStore.InitializeStore(configuration.GetSettings<RebirthsConfiguration>());

        return services;
    }

    public static async Task<IServiceCollection> ConfigureDBContextAsync(this IServiceCollection services, IConfiguration configuration, string[] args)
    {
        var connectionPoolSettings = configuration.GetSettings<ConnectionPoolSettings>();

        var connection = connectionPoolSettings.UseLocalConnectionString
            ? configuration.GetConnectionString(ConnectionStringName)
                ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' not found.")
            : await configuration.GetSecretOrThrowAsync<string>(connectionPoolSettings);

        services
        .AddPooledDbContextFactory<IngestorDbContext>(options =>
        {
            options.UseNpgsql(connection);
        }, connectionPoolSettings.PoolMaxSize);

        if (connectionPoolSettings.UpdateDatabaseOnStartup)
        {
            (_, _) = await new ConnectionStringProvider(connection)
                .ApplyDatabaseMigrationsAsync<IngestorDbContext>(args)
                .ConfigureAwait(false);
        }

        return services;
    }

    public static IServiceCollection AddChannelDependency(this IServiceCollection services)
    {
        var unboundedChannelOptions = new UnboundedChannelOptions
        {
            SingleReader = true,
            AllowSynchronousContinuations = false,
        };

        return services.AddSingleton(_ => Channel.CreateUnbounded<ThingsDataReceived>(unboundedChannelOptions));
    }

    public static async Task<IServiceCollection> AddSparkplugNETDependenciesAsync(this IServiceCollection services, IConfiguration configuration)
    {
        var bufferSettings = configuration.GetSettings<BufferSettings>();
        services.AddSingleton(_ => bufferSettings);

        SparkplugApplicationOptions applicationOptions = await BuildSparkplugApplicationOptionsAsync(configuration);
        services.AddSingleton(_ => applicationOptions);

        services.AddSingleton<ISparkplugEventListener, SparkplugEventListener>();
        services.AddSingleton<IKnownDeviceMetricsDatabase, KnownDeviceMetricsDatabase>();
        services.AddSingleton(x =>
            new SparkplugBase<Metric>.KnownMetricStorage(x.GetRequiredService<IKnownDeviceMetricsDatabase>()));
        services.AddSingleton(x => new SparkplugNet.VersionB.SparkplugApplication(
            x.GetRequiredService<SparkplugBase<Metric>.KnownMetricStorage>(),
            SparkplugSpecificationVersion.Version22));

        services.AddSingleton<InconsistentThingEventHandler>(x =>
        {
            var sparkplugEventListener = x.GetRequiredService<ISparkplugEventListener>() as SparkplugEventListener;

            return sparkplugEventListener!.OnInconsistentThingReceivedAsync;
        });

        return services;
    }

    public static async Task<SparkplugApplicationOptions> BuildSparkplugApplicationOptionsAsync(this IConfiguration configuration)
    {
        var sparkplugSettings = configuration.GetSettings<MqttSettings>();

        MqttConnectionSettings mqttConnectionSettings = await MqttSettingsResolver.GetMqttConnectionSettingsAsync(sparkplugSettings, configuration);
        X509Certificate2 clientCertificate = await MqttSettingsResolver.GetMqttClientCertificateAsync(sparkplugSettings, configuration);

        MqttClientTlsOptions options = new MqttClientTlsOptions
        {
            CertificateSelectionHandler = _ => clientCertificate,
            CertificateValidationHandler = _ => true,
            SslProtocol = System.Security.Authentication.SslProtocols.Tls12,
            UseTls = true,
            AllowUntrustedCertificates = false,
            IgnoreCertificateChainErrors = false,
            IgnoreCertificateRevocationErrors = false
        };

        var applicationOptions = new SparkplugApplicationOptions(
            brokerAddress: mqttConnectionSettings.Host,
            port: mqttConnectionSettings.Port,
            clientId: Guid.NewGuid().ToString(),
            userName: mqttConnectionSettings.Username,
            password: mqttConnectionSettings.Password,
            scadaHostIdentifier: "scada1",
            reconnectInterval: TimeSpan.FromSeconds(mqttConnectionSettings.TimeToReconnect),
            mqttProtocolVersion: SparkplugMqttProtocolVersion.V500,
            isPrimaryApplication: true,
            mqttTlsOptions: sparkplugSettings.IsLocalMqtt ? null : options,
            mqttWebSocketOptions: null,
            cancellationToken: null
        );

        return applicationOptions;
    }
}