using R2UT.IoT.Manager.Entities.Events.Interfaces;
using R2UT.IoT.Manager.Entities.WebHooks.Interfaces;

namespace R2UT.IoT.Manager.Entities.Events;

public class EventSubscriber
(
    IWebhookSender webhook
)
    : IEventSubscriber
{
    private readonly IWebhookSender _webhook = webhook;

    public void OnActionTracked<TWebhookData>(object sender, NotifyEventArgs<TWebhookData> eventArgs) where TWebhookData : class
    {
        Task.Run(async () =>
        {
            await _webhook.SendWebhookAsync(eventArgs.Uri, eventArgs.Method, eventArgs.EndpointContext);
        });
    }
}