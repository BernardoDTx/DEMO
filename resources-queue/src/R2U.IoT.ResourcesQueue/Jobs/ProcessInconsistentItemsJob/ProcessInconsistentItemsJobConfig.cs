using R2U.IoT.ResourcesQueue.Configs;

namespace R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob;

public class ProcessInconsistentItemsJobConfig : JobConfiguration
{
    public const string SectionName = nameof(JobConfiguration) + ":" + nameof(ProcessInconsistentItemsJobConfig);
    public int MaxRecoveryAttemptsPerItem { get; set; } = 0;
    public int DelayBetweenNodeAndDeviceProcessingInMinutes { get; set; } = 2;
}