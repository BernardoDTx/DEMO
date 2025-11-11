using DAE.IoT.Integration.Tests.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using R2UT.IoT.Ingestor;
using R2UT.IoT.Ingestor.Entities.Repositories;
using R2UT.SparkplugNet.Core;
using R2UT.SparkplugNet.Core.Enumerations;
using R2UT.SparkplugNet.Core.Interfaces;
using R2UT.SparkplugNet.VersionB.Data;

namespace DAE.IoT.Integration.Tests.Configs;

public static class MqttConfiguration
{
    public static IServiceCollection ConfigureMqttSparkplugSubscriber(this IServiceCollection services, IConfigurationRoot configuration, string[] args)
    {
        var applicationOptions = configuration
            .BuildSparkplugApplicationOptionsAsync()
            .GetAwaiter()
            .GetResult();

        services.AddSingleton(_ => applicationOptions);
        services.AddSingleton(x => new R2UT.SparkplugNet.VersionB.SparkplugApplication(
            new SparkplugBase<Metric>.KnownMetricStorage(false),
            SparkplugSpecificationVersion.Version22)
        );

        var queue = new MqttSparkplugQueueMessage();
        services.AddSingleton<IMqttMessageReceivedProvider>(queue);
        services.AddSingleton<IMqttMessageReceived>(queue);
        services.AddSingleton<IMqttSparkplugSubscriberMock, MqttSparkplugSubscriberMock>();

        services
            .ConfigureDBContextAsync(configuration, args)
            .GetAwaiter()
            .GetResult();

        services.AddSingleton<IKnownDeviceMetricsDatabase, KnownDeviceMetricsDatabase>();

        return services;
    }
}