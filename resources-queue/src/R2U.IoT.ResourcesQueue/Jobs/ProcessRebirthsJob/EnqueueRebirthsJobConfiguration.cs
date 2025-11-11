using R2U.IoT.ResourcesQueue.Configs;

namespace R2U.IoT.ResourcesQueue.Jobs.ProcessRebirthsJob;

public class EnqueueRebirthsJobConfiguration
{
    public const string SectionName = $"{JobsConfiguration.SectionName}:{nameof(EnqueueRebirthsJobConfiguration)}";

    public bool Enabled { get; set; }
    public required string Name { get; set; }
    public int MaxRetries { get; set; } = 1;
    public int DelayBetweenRetriesInSeconds { get; set; } = 10;
    public int DelayBetweenIterationsInSeconds { get; set; } = 1;
    public int MaxItemsPerIteration { get; set; } = 200;
    public int TimeInHoursBetweenConsecutiveRuns { get; set; } = 1;
}