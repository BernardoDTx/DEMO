using Ardalis.GuardClauses;
using DAE.IoT.InfluxDB.Client;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DAE.IoT.Integration.Tests.Common;
using DAE.IoT.Integration.Tests.Configs;
using DAE.IoT.Integration.Tests.Entities.Constants;
using DTx.Base.Common;
using DTx.Base.Common.Misc;
using DTx.Base.Domain.Common;
using DTx.Base.Infrastructure.Common;
using DTx.Base.WebApi.Configs;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using R2U.IoT.ResourcesQueue.Entities.Data;
using R2UT.SparkplugNet.Core.Interfaces;

namespace DAE.IoT.Integration.Tests;

public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        var configuration = new ConfigurationManager().BuildConfiguration<Startup>([]);

        var keyCloackBaseUrl = configuration.GetSettingsFrom<GlobalConfiguration, string>(x => x.BaseUrl)
            ?? throw new KeyNotFoundException(ConfigKeyNotFoundErrMsg(ConstantStrings.KeyCloackBaseUrl));

        var secrets = configuration.GetSection(ConstantStrings.CredentialsKey).Get<Secrets>()!;
        Guard.Against.Null(secrets, message: ConfigKeyNotFoundErrMsg(ConstantStrings.CredentialsKey));

        var users = configuration.GetSection(ConstantStrings.Users).Get<Users>()!;
        Guard.Against.Null(secrets, message: ConfigKeyNotFoundErrMsg(ConstantStrings.Users));

        var noderedAdminUser = configuration.GetSection(ConstantStrings.NodeRedAdminUser).Get<UserCredentials>()!;
        Guard.Against.Null(secrets, message: ConfigKeyNotFoundErrMsg(ConstantStrings.Users));

        var dittoBaseUrl = configuration.GetSettingsFrom<DittoConfiguration, string>(x => x.BaseUrl);
        Guard.Against.Null(dittoBaseUrl, message: ConfigKeyNotFoundErrMsg(ConstantStrings.DittoBaseUrl));

        var ioTManagerBaseUrl = configuration.GetSettingsFrom<IoTManagerConfiguration, string>(x => x.BaseUrl);
        Guard.Against.Null(ioTManagerBaseUrl, message: ConfigKeyNotFoundErrMsg(ConstantStrings.IotManagerBaseUrl));

        var connectionString = configuration.GetConnectionString(ConstantStrings.ResourcesQueueEFConnection);
        Guard.Against.Null(connectionString, message: ConfigKeyNotFoundErrMsg(ConstantStrings.ResourcesQueueEFConnection));

        InfluxDBSettings influxSection = configuration.GetSection(ConstantStrings.InfluxDBSettings).Get<InfluxDBSettings>()!;
        Guard.Against.Null(secrets, message: ConfigKeyNotFoundErrMsg(ConstantStrings.InfluxDBSettings));

        SimulatorConfiguration nodeRedSimulatorBaseUrls = configuration.GetSection(ConstantStrings.NodeRedSimulatorSettings).Get<SimulatorConfiguration>()!;
        Guard.Against.Null(nodeRedSimulatorBaseUrls, message: ConfigKeyNotFoundErrMsg(ConstantStrings.NodeRedSimulatorSettings));

        services
            .AddBaseCommon(configuration)
            .AddInfluxDBDependencies(influxSection);
        var regularUserConfig = new RegularUserConfig(users.RegularUser.Username, secrets.Realm);

        services.AddSingleton(regularUserConfig);
        services.AddSingleton<IDbContextFactory<ResourcesQueueDbContext>, ResourcesQueueDbContextFactory>(_ => new ResourcesQueueDbContextFactory(connectionString));
        services.AddSingleton<IUnitOfWork, UnitOfWork<ResourcesQueueDbContext>>();
        services.ConfigureDependencyInjectionContainer(configuration);
        services.ConfigureHttpClients(secrets, keyCloackBaseUrl, dittoBaseUrl, ioTManagerBaseUrl, nodeRedSimulatorBaseUrls, users, noderedAdminUser);

        services.ConfigureMqttSparkplugSubscriber(configuration, []);

        services.AddSingleton(x => ServiceFactory.GetPermissionsStore(
            x.GetRequiredService<IInfluxDBService>(),
            x.GetRequiredService<IHttpClientFactory>(),
            x.GetRequiredService<IKnownDeviceMetricsDatabase>())
        );
        services.Configure<TenantInfo>(configuration.GetSection(TenantInfo.SectionName));

        var serviceProvider = services.BuildServiceProvider();
        var influxDBService = serviceProvider.GetRequiredService<ServiceFactory>();
    }

    private string ConfigKeyNotFoundErrMsg(string key)
    {
        return $"Unable to find the required configuration key \"{key}\" needed for configuring tests.";
    }
}