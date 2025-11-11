using Dae.Vault.Client.SecretManagement;
using Dae.Vault.Client.SecretManagement.Interfaces;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DTx.Base.Common.OperationResultBase;
using Newtonsoft.Json;
using R2UT.IoT.Manager.Entities.CachedObjects.Ditto;
using R2UT.IoT.Manager.Entities.CachedObjects.InfluxDB.Interfaces;

namespace R2UT.IoT.Manager.Entities.CachedObjects.InfluxDB;

public class InfluxDBSettingsStore(ISecretManager secretManager, ILogger<DittoSettingsStore> logger) : IInfluxDBSettingsStore
{
    private readonly ISecretManager _secretManager = secretManager;
    private readonly ILogger<DittoSettingsStore> logger = logger;

    public async Task<IOperationResult<InfluxDBSettings>> GetInfluxDBSettingsAsync(string key, string path)
    {
        var opResult = new OperationResult<InfluxDBSettings>();

        try
        {
            var getJwtSecretsOpResult = await _secretManager.GetSecretAsync(key, path);

            if (getJwtSecretsOpResult.Result is SecretValue secretValue)
            {
                string InfluxDBSettingsAsString = secretValue.Value;
                var InfluxDBSettings = JsonConvert.DeserializeObject<InfluxDBSettings>(InfluxDBSettingsAsString);

                return opResult.SetValue(InfluxDBSettings);
            }
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, $"{nameof(DittoSettingsStore)}.{nameof(GetInfluxDBSettingsAsync)}: {ex.Message}.");
        }

        return opResult.AddNotFoundError($"{nameof(DittoSettingsStore)}.{nameof(GetInfluxDBSettingsAsync)}", "InfluxDBSettings Not Found");
    }
}
