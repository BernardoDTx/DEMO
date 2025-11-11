using R2U.IoT.ResourcesQueue.Configs;

namespace R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob;

public class ProcessUnresponsiveItemsJobConfig : JobConfiguration
{
    public const string SectionName = nameof(JobConfiguration) + ":" + nameof(ProcessUnresponsiveItemsJobConfig);
    public int MaxRecoveryAttemptsPerItem { get; set; } = 0;
    public int AllowedInactivityTimeInHours { get; set; } = 10;
    public int DelayBetweenNodeAndDeviceProcessingInMinutes { get; set; } = 2;
    public int DelayBetweenIterationInSeconds { get; set; } = 15;
    public int MaxUnresponsiveDevicesPerIteration { get; set; } = 200;
    public int TimeInSecondsToWaitBetweenRequestsToPreventThrottling { get; set; } = 1;
}