using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using Microsoft.Extensions.Configuration;

namespace R2UT.IoT.Ingestor.Configs;

public abstract class Section
{
}

public static class SectionExtensions
{
    public static T GetSettings<T>(this IConfiguration configuration)
    {
        return configuration.GetSection(typeof(T).Name).Get<T>()
            ?? throw new ArgumentNullException($"{typeof(T).Name} is missing in the configuration file");
    }
}

public class MqttSettings : Section
{
    public const string SectionName = nameof(MqttSettings);
    public bool IsLocalMqtt { get; set; }
    public CertificateProviderSettings CertificateProviderSettings { get; set; }
    public MqttConnectionProviderSettings MqttConnectionProviderSettings { get; set; }
}

public class MqttConnectionProviderSettings : VaultSecretReference
{
    public MqttConnectionSettings? FallbackMqttConnectionSettings { get; set; }
}

public class MqttConnectionSettings
{
    public string Host { get; set; }
    public int Port { get; set; }
    public string Password { get; set; }
    public string Username { get; set; }
    public string Topic { get; set; }
    public int TimeToReconnect { get; set; }
}

public class CertificateProviderSettings : VaultSecretReference
{
    public string? FallbackCertificatePath { get; set; } = null;
}

public class BufferSettings : Section
{
    public int BufferMessageSize { get; set; }
    public int BufferMaxTimeMs { get; set; }
}

public class VaultSecretReference
{
    public string? Path { get; set; } = null;

    public string? Key { get; set; } = null;

    public void ValidateVaultSecretReferece()
    {
        if (string.IsNullOrEmpty(Key))
            throw new ArgumentException("Key must be provided for Vault retrieval.", nameof(Key));

        if (string.IsNullOrEmpty(Path))
            throw new ArgumentException("Path must be provided for Vault retrieval.", nameof(Path));
    }
}

public class InfluxDBProviderSettings : VaultSecretReference
{
    public const string SectionName = nameof(InfluxDBProviderSettings);

    public bool UseFallbackSettings { get; set; }

    public InfluxDBSettings? FallbackInfluxDBSettings { get; set; } = null;
}