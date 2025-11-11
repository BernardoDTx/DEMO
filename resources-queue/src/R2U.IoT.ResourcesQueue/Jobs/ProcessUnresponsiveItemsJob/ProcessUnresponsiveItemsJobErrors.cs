using DTx.Base.Common.ErrorHandler;

namespace R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob;

public static class ProcessUnresponsiveItemsJobErrors
{
    public static Error FailedToSaveUnresponsiveItems(params string[] thingIds)
        => ErrorHelpers.GetError(
            ErrorType.Failure,
            "Failed to save unresponsive items.",
            $"Failed to save unresponsive items for Thing IDs: {string.Join(", ", thingIds)}.");

    public static Error FailedToGetUnresponsiveDevices()
        => ErrorHelpers.GetError(
            ErrorType.Failure,
            "Failed to get unresponsive devices.");

    public static Error FailedSendRebirth(string thingId)
        => ErrorHelpers.GetError(
            ErrorType.Failure,
            "Failed to send rebirth message.",
            $"Failed to send rebirth message for Thing ID: {thingId}.");

    public static Error FailedToSetUnhealthyDeviceProperties(string thingId)
        => ErrorHelpers.GetError(
            ErrorType.Failure,
            "Failed to set unhealthy device properties.",
            $"Failed to set unhealthy device properties for Thing ID: {thingId}.");

    public static Error FailedToRetrieveQueueItems()
        => ErrorHelpers.GetError(
            ErrorType.Failure,
            "Failed to retrieve queue items.");

    public static Error FailedToUpdateQueueItems(List<Guid> newUnhealthyDeviceIds)
        => ErrorHelpers.GetError(
            ErrorType.Failure,
            "Failed to update queue items.",
            $"Failed to update queue items for new unhealthy device IDs: {string.Join(", ", newUnhealthyDeviceIds)}.");
}
