using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace R2UT.IoT.Ingestor.Configs;

public static class MqttSettingsResolver
{
    public static async Task<MqttConnectionSettings> GetMqttConnectionSettingsAsync(MqttSettings sparkplugSettings, IConfiguration configuration)
    {
        if (sparkplugSettings.IsLocalMqtt)
            return sparkplugSettings.MqttConnectionProviderSettings.FallbackMqttConnectionSettings
                ?? throw new InvalidOperationException("Fallback MQTT connection settings must be provided for local MQTT.");

        return await configuration.GetSecretOrThrowAsync<MqttConnectionSettings>(sparkplugSettings.MqttConnectionProviderSettings);
    }

    public static async Task<X509Certificate2> GetMqttClientCertificateAsync(MqttSettings sparkplugSettings, IConfiguration configuration)
    {
        if (sparkplugSettings.IsLocalMqtt)
            return new X509Certificate2(sparkplugSettings.CertificateProviderSettings.FallbackCertificatePath ??
                throw new InvalidOperationException("Fallback certificate path must be provided for local MQTT."));

        var mqttCertificate = await configuration.GetSecretOrThrowAsync<string>(sparkplugSettings.CertificateProviderSettings);

        if (string.IsNullOrEmpty(mqttCertificate))
            throw new InvalidOperationException("MQTT client certificate could not be retrieved from Vault.");

        return new X509Certificate2(Encoding.ASCII.GetBytes(mqttCertificate));
    }
}