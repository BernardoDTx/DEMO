namespace R2U.IoT.ResourcesQueue.Entities.Exceptions;

[Serializable]
public sealed class FetchDittoDevicesException : Exception
{
    public FetchDittoDevicesException()
    {
    }

    public FetchDittoDevicesException(string? message, Exception? innerException = null) : base(message, innerException)
    {
    }
}
