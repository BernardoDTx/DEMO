using R2U.IoT.ResourcesQueue.Constants;

namespace R2U.IoT.ResourcesQueue.Tests.Configs;

public abstract class Section
{
}

public class DittoConfiguration : Section
{
    public const string SectionName = ConstantStrings.DittoConfiguration;
    public string BaseUrl { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
}

public class NodeRedSimulatorSettings : Section
{
    public const string SectionName = ConstantStrings.NodeRedSimulatorSettings;
    public string BaseUrl { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
}