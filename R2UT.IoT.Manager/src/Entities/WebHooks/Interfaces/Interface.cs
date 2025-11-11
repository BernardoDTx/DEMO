namespace R2UT.IoT.Manager.Entities.WebHooks.Interfaces;

public interface IWebhookSender
{
    Task SendWebhookAsync<TWebHookData>(Uri abosulteUri, string method, TWebHookData? data = null) where TWebHookData : class;
}