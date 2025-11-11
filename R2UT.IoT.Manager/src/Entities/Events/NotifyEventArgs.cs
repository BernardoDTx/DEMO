namespace R2UT.IoT.Manager.Entities.Events;

public class NotifyEventArgs<TWebHookData> : EventArgs
    where TWebHookData : class
{
    public Uri Uri { get; set; }

    public string Method { get; set; }

    public EndpointContext<TWebHookData> EndpointContext { get; set; }
}
