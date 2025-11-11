using DTx.Base.Common.ErrorHandler;

namespace R2U.IoT.ResourcesQueue.Entities.Exceptions;

[Serializable]
public sealed class UpdateFailedException : Exception
{
    public UpdateFailedException(string message) : base(message)
    {
    }

    public UpdateFailedException(Error error) : base(error.PrivateDescription)
    {
    }
}