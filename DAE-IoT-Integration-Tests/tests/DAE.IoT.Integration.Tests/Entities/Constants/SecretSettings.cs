namespace DAE.IoT.Integration.Tests.Entities.Constants;

public class Secrets
{
    public string ClientId { get; set; }
    public string ClientSecret { get; set; }
    public string TokenEndpoint { get; set; }
    public string Realm { get; set; }
    public string ResourcesManagerEndpoint { get; set; }
    public string UserManagerEndpoint { get; set; }
    public string DAEAuthPrefix { get; set; } = "/dae-auth";
}

public static class ConstantStrings
{
    public const string ResourcesQueueEFConnection = "ResourcesQueueEFConnection";
        
    public const string CredentialsKey = "ServiceCredentials";

    public const string InfluxDBSettings = "InfluxDBSettings";

    public const string KeyCloackBaseUrl = "Keycloak BaseUrl";
    
    public const string DittoBaseUrl = "Ditto BaseUrl";

    public const string IotManagerBaseUrl = "Iot manager BaseUrl";
    
    public const string Users = "Users";

    public const string NodeRedSimulatorSettings = "NodeRedSimulatorSettings";

    public const string NodeRedAdminUser = "NodeRedAdminUser";
}