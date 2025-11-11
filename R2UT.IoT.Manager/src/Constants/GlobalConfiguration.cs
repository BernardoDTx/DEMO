namespace R2UT.IoT.Manager.Constants;

public abstract class Section
{
}

public static class SectionExtensions
{
    public static T GetSettings<T>(this IConfiguration configuration)
        where T : Section, new()
    {
        return configuration.GetSection(typeof(T).Name).Get<T>()
            ?? throw new ArgumentNullException($"{typeof(T).Name} is missing in the configuration file");
    }
}

public class SettingsConfiguration
{
    public AuthServer AuthServer { get; set; }
    public GlobalConfiguration GlobalConfiguration { get; set; }
    public Resourcesmanager ResourcesManager { get; set; }
    public ServiceCredentials ServiceCredentials { get; set; }
    public VaultServer VaultServer { get; set; }
}

public class AuthServer : Section
{
    public const string SectionName = nameof(AuthServer);
    public string PartialIssuer { get; set; }
    public string CertsEndpoint { get; set; }
}

public class GlobalConfiguration : Section
{
    public const string SectionName = nameof(GlobalConfiguration);
    public string BaseUrl { get; set; }
}

public class Resourcesmanager : Section
{
    public const string SectionName = nameof(Resourcesmanager);
    public string Endpoint { get; set; }
}

public class ServiceCredentials : Section
{
    public const string SectionName = nameof(ServiceCredentials);
    public string ClientId { get; set; }
    public string ClientSecret { get; set; }
    public string TokenEndpoint { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
}

public class VaultServer : Section
{
    public const string SectionName = nameof(VaultServer);
    public string Endpoint { get; set; }
}

public class KeycloakSettings : Section
{
    public const string SectionName = nameof(KeycloakSettings);
    public string Realm { get; set; }
    public string ServerUrl { get; set; }
}

public class WebhookSettings
{
    public string From { get; set; }
    public string To { get; set; }
    public string FromMethod { get; set; } = "POST";
    public string ToMethod { get; set; } = "POST";
}