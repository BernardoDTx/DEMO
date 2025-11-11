namespace R2UT.IoT.Manager.Entities.Events;

public delegate void NotifyEventHandler<TWebhookData>(object sender, NotifyEventArgs<TWebhookData> e) where TWebhookData : class;
