using DTx.Base.Common.ErrorHandler;

namespace R2U.IoT.ResourcesQueue.Entities.Exceptions;

[Serializable]
public sealed class GetQueueItemsException : Exception
{
    public GetQueueItemsException(string message) : base(message)
    {
    }

    public GetQueueItemsException(Error error) : base(error.PrivateDescription)
    {
    }
}