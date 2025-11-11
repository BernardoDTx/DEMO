using Microsoft.Extensions.Configuration;

namespace AggregateTaskGenerator.Configs;

public static class SectionExtensions
{
    public static T GetSettings<T>(this IConfiguration configuration)
    {
        return configuration.GetSection(typeof(T).Name).Get<T>()
            ?? throw new ArgumentNullException($"{typeof(T).Name} is missing in the configuration file");
    }
}

public class InfluxSettings
{
    public string Url { get; set; }
    public string Token { get; set; }
    public string Org { get; set; }
    public string Bucket { get; set; }
    public int FromLevel { get; set; } = 0;
    public int ToLevel { get; set; } = 50;
    public int TaskTimeOffsetInSeconds { get; set; } = 20;
    public bool SendTasksToInflux { get; set; } = true;
}