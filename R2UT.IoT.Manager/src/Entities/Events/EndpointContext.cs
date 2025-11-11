namespace R2UT.IoT.Manager.Entities.Events;

public record EndpointContext<TWebHookBody>(string RelativePath, string HttpVerb, int StatusCode, TWebHookBody? Data = null) where TWebHookBody : class;