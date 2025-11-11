using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DAE.IoT.Manager.Client.Entities.TimeseriesRouter;
using DAE.IoT.Integration.Tests.Constants;
using DAE.IoT.Integration.Tests.Configs;
using DTx.Base.Common.LoggingExtensions;
using R2UT.SparkplugNet.Core.Interfaces;
using DAE.IoT.Manager.Client.Entities.Common;

namespace DAE.IoT.Integration.Tests.Common;

public class ServiceFactory
{
    private static readonly object _lock = new object();
    private static Lazy<ServiceFactory>? _instance = null;
    private readonly IHttpClientFactory _httpClientFactory;
    public static ServiceFactory Instance { get { return _instance!.Value; } }
    private readonly IInfluxDBService _influxService;
    private readonly IKnownDeviceMetricsDatabase _knownDeviceMetricsDatabase;

    private ServiceFactory(IInfluxDBService influxDBService, IHttpClientFactory httpClientFactory, IKnownDeviceMetricsDatabase knownDeviceMetricsDatabase)
    {
        _influxService = influxDBService;
        _httpClientFactory = httpClientFactory;
        _knownDeviceMetricsDatabase = knownDeviceMetricsDatabase;
    }

    public static ServiceFactory GetPermissionsStore(IInfluxDBService influxDBService, IHttpClientFactory httpClientFactory, IKnownDeviceMetricsDatabase knownDeviceMetricsDatabase)
    {
        lock (_lock)
        {
            _instance ??= new Lazy<ServiceFactory>(() =>
                new ServiceFactory(influxDBService, httpClientFactory, knownDeviceMetricsDatabase));
            return _instance.Value;
        }
    }

    public static IInfluxDBService GetInfluxDBService()
    {
        return Instance._influxService;
    }

    public static IKnownDeviceMetricsDatabase GetKnownDeviceMetricsDatabaseService()
    {
        return Instance._knownDeviceMetricsDatabase;
    }

    private Dictionary<Type, object> timeseriesRouterClients = [];

    public static dynamic GetITimeseriesRouterClient(string permission) => permission switch
    {
        Permission.RegularUser => GetOrCreateTimeseriesRouterClient<IotManagerRegularClient>(),
        Permission.SuperAdmin => GetOrCreateTimeseriesRouterClient<IotManagerSuperAdminClient>(),
        Permission.IotManager => GetOrCreateTimeseriesRouterClient<IotManagerIotClient>(),
        Permission.Anonymous => GetOrCreateTimeseriesRouterClient<IotManagerAnonymousClient>()
    };

    private static dynamic GetOrCreateTimeseriesRouterClient<T>()
    {
        Type concreteType = typeof(TimeseriesRouterClient<T>);

        if (Instance.timeseriesRouterClients.TryGetValue(concreteType!, out var obj)) return obj;

        var result = new TimeseriesRouterClient<T>
        (
            Instance._httpClientFactory,
            LoggerProvider.GetLogger<TimeseriesRouterClient<T>>(),
            new IoTManagerEndpointPrefix<T>(string.Empty)
        );

        Instance.timeseriesRouterClients[concreteType!] = result;

        return result;
    }
}