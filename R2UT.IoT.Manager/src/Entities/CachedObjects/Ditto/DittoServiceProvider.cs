using DTx.Base.Common.LoggingExtensions;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants.Interfaces;
using DTx.Base.Common.Misc;
using R2UT.IoT.Manager.Entities.CachedObjects.Ditto.Interfaces;
using DTx.Base.Common.OperationResultBase;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;

namespace R2UT.IoT.Manager.Entities.CachedObjects.Ditto;

public class DittoServiceProvider
{
    private static readonly object _lock = new object();

    private DittoServiceProvider()
    {
    }

    public static DittoServiceProvider CreateInstance()
    {
        lock (_lock)
        {
            _instance ??= new Lazy<DittoServiceProvider>(() =>
                new DittoServiceProvider());

            return _instance.Value;
        }
    }

    private static Lazy<DittoServiceProvider>? _instance = null;
    private Dictionary<string, IDittoClient<DittoProxy>> _cachedDittoClients = [];

    public static async Task<IDittoClient<DittoProxy>> GetDittoServiceClientAsync
    (
        IGetCurrentTenantUsingRequestContext getCurrentTenantUsingRequestContext,
        IGetDittoSettings getDittoSettings,
        IHttpClientFactory httpClientFactory
    )
    {
        var _logger = LoggerProvider.GetLogger<DittoServiceProvider>();
        const string location = nameof(DittoServiceProvider) + "." + nameof(GetDittoServiceClientAsync);

        var currentTenant = await getCurrentTenantUsingRequestContext.ExecuteAsync();
        var tenantId = currentTenant.Result?.Id;

        if (_instance!.Value._cachedDittoClients.ContainsKey(tenantId!.ToString()!))
        {
            _logger
                .LogInformation($"{location}- DittoService Found in Cache. TenantId: {tenantId}.");

            return _instance!.Value._cachedDittoClients[tenantId!.ToString()!];
        }

        IOperationResult<DittoSettings> dittoSettingsOp = await getDittoSettings.ExecuteAsync();
        if (dittoSettingsOp.HasErrors)
        {
            var error = dittoSettingsOp.Errors.First();

            _logger
                .LogError($"{location}- DittoSettings Not Found. TenantId: {tenantId}. Errors: {error.PrivateDescription
                .IfIsNullOrEmptyThen(error.PublicDescription)}");

            return null;
        }

        DittoSettings settings = dittoSettingsOp.Result!;
        DittoHttpClientFactory dittoHttpClientFactory = new(httpClientFactory, new(settings.BaseUrl));
        DittoClient<DittoProxy> dittoService = new
        (
            dittoHttpClientFactory,
            LoggerProvider.GetLogger<DittoClient<DittoProxy>>(),
            new DittoEndpointPrefix<DittoProxy>(settings.Prefix)
        );

        _instance!.Value._cachedDittoClients[tenantId!.ToString()!] = dittoService;

        _logger.LogInformation($"{location}- DittoService Created and cached successfully. TenantId: {tenantId}.");

        return dittoService;
    }
}
