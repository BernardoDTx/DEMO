using Newtonsoft.Json;
using Dae.Vault.Client.SecretManagement;
using DTx.Base.Common.OperationResultBase;
using Dae.Vault.Client.SecretManagement.Interfaces;
using R2UT.IoT.Manager.Entities.CachedObjects.Ditto.Interfaces;

namespace R2UT.IoT.Manager.Entities.CachedObjects.Ditto;

public class DittoSettingsStore(ISecretManager secretManager, ILogger<DittoSettingsStore> logger) : IDittoSettingsStore
{
    private readonly ISecretManager _secretManager = secretManager;

    public async Task<IOperationResult<DittoSettings>> GetDittoSettingsAsync(string key, string path)
    {
        var opResult = new OperationResult<DittoSettings>();

        try
        {
            var getJwtSecretsOpResult = await _secretManager.GetSecretAsync(key, path);

            if (getJwtSecretsOpResult.Result is SecretValue secretValue)
            {
                string jwtSecretKeyAsString = secretValue.Value;
                var jwtSecretKey = JsonConvert.DeserializeObject<DittoSettings>(jwtSecretKeyAsString);

                return opResult.SetValue(jwtSecretKey);
            }
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, $"{nameof(DittoSettingsStore)}.{nameof(GetDittoSettingsAsync)}: {ex.Message}.");
        }

        return opResult.AddNotFoundError($"{nameof(DittoSettingsStore)}.{nameof(GetDittoSettingsAsync)}", "DittoSettings Not Found");
    }
}