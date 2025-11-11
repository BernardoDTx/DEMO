namespace R2UT.IoT.Manager.Entities.Common;

public class AuthServerProvider
{
}

public class AuthServerClientProvider
{
}

public static class HttpClients
{
    public const string AnonymousHttpClient = "AnonymousHttpClient";

    public const string TenantManager = "Tenant Manager HttpClient";

    public const string SSEClient = "The SSE HttpClient used to connect to ditto for real-time updates.";

    public const string DittoProxy =  nameof(DittoProxy);

    public const string WebhookSender = nameof(WebhookSender);
}