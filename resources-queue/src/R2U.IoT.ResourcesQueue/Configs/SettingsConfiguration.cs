using R2U.IoT.ResourcesQueue.Constants;
using R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob;

namespace R2U.IoT.ResourcesQueue.Configs;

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

    public static string ConfigKeyNotFoundErrMsg(string key)
    {
        return $"Unable to find the required configuration key \"{key}\".";
    }
}

public class ResourceManagerSettings
{
    public const string SectionName = ConstantStrings.ResourcesManager;
    public required string Endpoint { get; set; }
}

public class DittoServiceSettings : Section
{
    public const string SectionName = nameof(DittoServiceSettings);
    public string BaseUrl { get; set; }
    public string EndpointsPrefix { get; set; }
}

public class HangfireConfiguration
{
    public const string SectionName = nameof(HangfireConfiguration);
    public int MaxRetryCount { get; set; }
    public required int[] DelaysInSeconds { get; set; }
    public int WorkerCount { get; set; }
    public required string OnAttemptsExceeded { get; set; }
}

public class JobsConfiguration : Section
{
    public const string SectionName = nameof(JobsConfiguration);

    public required ProcessQueueItemsJobConfiguration ProcessQueueItemsJobConfiguration { get; set; }

    public required ProcessInconsistentItemsJobConfig ProcessInconsistentItemsJobConfiguration { get; set; }

    public required ProcessUnresponsiveItemsJobConfig ProcessUnresponsiveItemsJobConfiguration { get; set; }
}

public class JobConfiguration
{
    public required string Schedule { get; set; }
    public required string Type { get; set; }
    public required bool Enabled { get; set; }
    public required string Name { get; set; }
}

public class ProcessQueueItemsJobConfiguration : JobConfiguration
{
    public const string SectionName = nameof(ProcessQueueItemsJobConfiguration);
}

public class ConnectionStrings
{
    public const string SectionName = nameof(ConnectionStrings);
    public required string EFConnection { get; set; }
}

public class DatabaseSettings : Section
{
    public const string SectionName = nameof(DatabaseSettings);
    public required bool UseEFConnection { get; set; }
    public bool UpdateDatabaseOnStartup { get; set; } = false;
    public string? Key { get; set; } = null;
    public string? Path { get; set; } = null;

    public void ValidateVaultSecretReferece()
    {
        if (!UseEFConnection)
        {
            if (string.IsNullOrWhiteSpace(Key))
                throw new ArgumentNullException(SectionExtensions.ConfigKeyNotFoundErrMsg($"{SectionName}:{nameof(Key)}"));

            if (string.IsNullOrWhiteSpace(Path))
                throw new ArgumentNullException(SectionExtensions.ConfigKeyNotFoundErrMsg($"{SectionName}:{nameof(Path)}"));
        }
    }
}