namespace R2U.IoT.ResourcesQueue.Entities.Exceptions;

[Serializable]
public sealed class FailToSaveUnresponsiveItemsException : Exception
{
    public FailToSaveUnresponsiveItemsException()
    {
    }

    public FailToSaveUnresponsiveItemsException(string? message, Exception? innerException = null) : base(message, innerException)
    {
    }
}
