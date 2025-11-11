namespace R2U.IoT.ResourcesQueue.Tests.Configs;

public record ConnectionStatus
{
    public ConnectionStatusValue? lastMetricAt { get; set; }
    public ConnectionStatusValue? lastBirthAt { get; set; }
    public ConnectionStatusValue? lastDeathAt { get; set; }
}

public record ConnectionStatusValue
{
    public string? name { get; set; }
    public long? timestamp { get; set; }
}