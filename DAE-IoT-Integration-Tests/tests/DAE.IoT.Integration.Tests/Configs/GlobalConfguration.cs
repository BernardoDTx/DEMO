namespace DAE.IoT.Integration.Tests.Configs;

public abstract class Section
{
}

public class GlobalConfiguration : Section
{
    public const string SectionName = "GlobalConfiguration";
    public string BaseUrl { get; set; }
}

public class DittoConfiguration : Section
{
    public const string SectionName = "DittoConfiguration";
    public string BaseUrl { get; set; }
}

public class IoTManagerConfiguration : Section
{
    public const string SectionName = "IoTManagerConfiguration";
    public string BaseUrl { get; set; }
}

public class ConnectionStrings
{
    public const string SectionName = "ConnectionStrings";
    public string ResourcesQueueEFConnection { get; set; }
}

public class SimulatorConfiguration : Section
{
    public const string SectionName = "NodeRedSimulatorSettings";
    public string BaseUrlInstance1 { get; set; }
    public string BaseUrlInstance2 { get; set; }
    public string BaseUrlInstance3 { get; set; }
    public string BaseUrlInstance4 { get; set; }
}

public class Users
{
    public const string SectionName = "Users";
    public UserCredentials SuperAdmin { get; set; }
    public UserCredentials IotManager { get; set; }
    public UserCredentials RegularUser { get; set; }
}

public class UserCredentials
{
    public string Username { get; set; }
    public string Password { get; set; }
}