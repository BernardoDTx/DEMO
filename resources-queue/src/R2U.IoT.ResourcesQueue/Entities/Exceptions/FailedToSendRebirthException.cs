using DTx.Base.Common.ErrorHandler;
using R2U.IoT.ResourcesQueue.Constants;

namespace R2U.IoT.ResourcesQueue.Entities.Exceptions;

[Serializable]
public sealed class FailedToSendRebirthException : Exception
{
    public FailedToSendRebirthException(string message) : base(message)
    {
    }
    public FailedToSendRebirthException(List<Error> errors) : base(errors.JoinErrorMessages())
    {
    }
}
