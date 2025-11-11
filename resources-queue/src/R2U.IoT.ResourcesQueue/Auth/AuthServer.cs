namespace R2U.IoT.ResourcesQueue.Auth;

public class AuthServer 
{
    public const string SectionName = "AuthServer";
    public string PartialIssuer { get; set; }
    public string CertsEndpoint { get; set; }
}
 
public class GlobalConfiguration 
{
    public const string SectionName = "GlobalConfiguration";
    public string BaseUrl { get; set; }
}