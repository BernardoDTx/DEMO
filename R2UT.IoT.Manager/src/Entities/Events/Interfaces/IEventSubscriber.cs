namespace R2UT.IoT.Manager.Entities.Events.Interfaces;

public interface IEventSubscriber
{
    void OnActionTracked<TWebhookData>(object sender, NotifyEventArgs<TWebhookData> body) where TWebhookData : class;
}