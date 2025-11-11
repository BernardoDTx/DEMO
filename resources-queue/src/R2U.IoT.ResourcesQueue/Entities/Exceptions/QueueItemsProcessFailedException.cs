using DTx.Base.Common.ErrorHandler;

namespace R2U.IoT.ResourcesQueue.Entities.Exceptions;

[Serializable]
public sealed class QueueItemsProcessFailedException : Exception
{
    public QueueItemsProcessFailedException(string message) : base(message)
    {
    }

    public QueueItemsProcessFailedException(Error error) : base(error.PrivateDescription)
    {
    }
}