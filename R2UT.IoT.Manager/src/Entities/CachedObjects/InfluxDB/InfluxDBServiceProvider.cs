using InfluxDB.Client;
using FluentValidation;
using DTx.Base.Common.Misc;
using DTx.Base.WebApi.Misc;
using System.Net.Http.Headers;
using DTx.Base.Common.LoggingExtensions;
using InfluxLogLevel = InfluxDB.Client.Core.LogLevel;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants.Interfaces;
using R2UT.IoT.Manager.Entities.CachedObjects.InfluxDB.Interfaces;

namespace R2UT.IoT.Manager.Entities.CachedObjects.InfluxDB;

public class InfluxDBServiceProvider
{
    private const int InfluxDBClientTimeoutMinutes = 10;
    private static readonly object _lock = new object();

    private InfluxDBServiceProvider()
    {
    }

    public static InfluxDBServiceProvider CreateInstance()
    {
        lock (_lock)
        {
            _instance ??= new Lazy<InfluxDBServiceProvider>(() =>
                new InfluxDBServiceProvider());

            return _instance.Value;
        }
    }

    private static Lazy<InfluxDBServiceProvider>? _instance = null;
    private Dictionary<string, IInfluxDBService> _cachedInfluxDBClients = [];

    public static async Task<IInfluxDBService> GetInfluxDBServiceClientAsync
    (
        IGetCurrentTenantUsingRequestContext getCurrentTenantUsingRequestContext,
        IGetInfluxDBSettings getInfluxDBSettings,
        IHttpClientFactory httpClientFactory,
        IValidator<InfluxHistoryParams> historyParamsValidator,
        IValidator<InfluxAggregatedParams> aggregatedParamsValidator,
        IValidator<InfluxDataAggregationParams> dataAggregationParamsValidator
    )
    {
        var _logger = LoggerProvider.GetLogger<InfluxDBServiceProvider>();
        const string location = nameof(InfluxDBServiceProvider) + "." + nameof(GetInfluxDBServiceClientAsync);

        var currentTenant = await getCurrentTenantUsingRequestContext.ExecuteAsync();
        var tenantId = currentTenant.Result?.Id;

        if (_instance!.Value._cachedInfluxDBClients.ContainsKey(tenantId!.ToString()!))
        {
            _logger
                .LogInformation($"{location}- InfluxDBService Found in Cache. TenantId: {tenantId}.");

            return _instance!.Value._cachedInfluxDBClients[tenantId!.ToString()!];
        }

        var influxDBSettings = await getInfluxDBSettings.ExecuteAsync();
        if (influxDBSettings.HasErrors)
        {
            var error = influxDBSettings.Errors.First();

            _logger
                .LogError($"{location}- InfluxDBSettings Not Found. TenantId: {tenantId}. Errors: {error.PrivateDescription
                .IfIsNullOrEmptyThen(error.PublicDescription)}");

            return null;
        }

        InfluxDBSettings settings = influxDBSettings.Result!;
        InfluxDBClientOptions options = InfluxDBClientOptions.Builder
            .CreateNew()
            .TimeOut(TimeSpan.FromMinutes(InfluxDBClientTimeoutMinutes))
            .Bucket(settings.Bucket)
            .AuthenticateToken(settings.Token)
            .Org(settings.Org)
            .Url(settings.Url)
            .LogLevel(InfluxLogLevel.Basic)
            .SetHttpClient(GetInfluxHttpClient(settings, httpClientFactory))
            .Build();
        InfluxDBClient influxDbClient = new(options);
        InfluxDBService influxDBService = new(
            influxDbClient,
            settings,
            historyParamsValidator,
            aggregatedParamsValidator,
            dataAggregationParamsValidator,
            LoggerProvider.GetLogger<InfluxDBService>());

        _instance!.Value._cachedInfluxDBClients[tenantId!.ToString()!] = influxDBService;

        _logger
            .LogInformation($"{location}- InfluxDBService Created and cached successfully. TenantId: {tenantId}.");

        return influxDBService;
    }

    private static HttpClient GetInfluxHttpClient(InfluxDBSettings settings, IHttpClientFactory httpClientFactory)
    {
        var client = httpClientFactory.CreateClient();

        client.BaseAddress = new Uri(settings.Url);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Token", settings.Token);
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        client.Timeout = TimeSpan.FromMinutes(InfluxDBClientTimeoutMinutes);

        return client;
    }
}