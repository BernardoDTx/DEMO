using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using Microsoft.Extensions.Configuration;

namespace R2UT.IoT.Ingestor.Configs;

public static class InfluxDBSettingsResolver
{
    public static async Task<InfluxDBSettings> GetInfluxDBSettingsAsync(this IConfiguration configuration)
    {
        var providerSettings = configuration
            .GetSection(InfluxDBProviderSettings.SectionName)
            .Get<InfluxDBProviderSettings>() ?? throw new InvalidOperationException("InfluxDB provider settings are missing in the configuration file.");

        if (providerSettings.UseFallbackSettings)
            return providerSettings.FallbackInfluxDBSettings
                ?? throw new InvalidOperationException("Fallback InfluxDB settings must be provided when 'UseFallbackSettings' is true.");

        return await configuration.GetSecretOrThrowAsync<InfluxDBSettings>(providerSettings);
    }
}