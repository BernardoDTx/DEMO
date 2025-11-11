namespace R2UT.IoT.Ingestor.Configs;

public class ConnectionPoolSettings : VaultSecretReference
{
    public string SectionName = nameof(ConnectionPoolSettings);
    public int PoolMaxSize { get; set; } = 10;
    public bool UseLocalConnectionString { get; set; }
    public bool UpdateDatabaseOnStartup { get; set; }
}

public class RebirthsConfiguration
{
    public const string SectionName = nameof(RebirthsConfiguration);
    public int MaxSecondsBetweenRebirths { get; set; }
}

public class ServiceCredentials : Section
{
    public const string SectionName = nameof(ServiceCredentials);
    public string ClientId { get; set; }
    public string ClientSecret { get; set; }
    public string TokenEndpoint { get; set; }
}

public class GlobalConfiguration : Section
{
    public const string SectionName = nameof(GlobalConfiguration);
    public string BaseUrl { get; set; }
}

public class ResourcesQueueEndpoints
{
    public const string SectionName = nameof(ResourcesQueueEndpoints);
    public string SendNodeRebirths { get; set; }
}