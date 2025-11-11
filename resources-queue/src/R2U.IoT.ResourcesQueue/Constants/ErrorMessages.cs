using DTx.Base.Common.ErrorHandler;

namespace R2U.IoT.ResourcesQueue.Constants;

public static class ErrorMessages
{
    public const string FailedAddToQueue = "Failed to add item to the queue.";

    public const string FailedDeleteFromQueue = "Failed to delete item from the queue.";

    public static string FailedDeleteFromQueueWithId(string thingId) => $"{FailedDeleteFromQueue} Id:{thingId}.";

    public const string FailedUpdateFromQueue = "Failed to update item from the queue.";

    public const string FailedUpsertKeycloakResource = "Failed to upsert keycloak resource.";

    public const string FailedDeleteKeycloakResource = "Failed to delete keycloak resource.";

    public static string FailedUpsertKeycloakResourceById(string thingId) => $"{FailedUpsertKeycloakResource} Id: {thingId}";

    public const string FailedGetInconsistentItemsList = "Failed to get the list of Inconsistent queue items.";

    public const string FailedGetkeycloakNotProcessedItemsList = " Failed to get the list of keycloak not processed queue items.";

    public const string FailedProcessInconsistentItems = "Failed to process inconsistent resources.";

    public const string FailedProcessHighPriorityItems = "Failed to process high priority queue items.";

    public const string FailedProcessLowPriorityItems = "Failed to process low priority queue items.";

    public static string FailedSendRebirth(string thingId) => $"Failed to send rebirth command to device with Id: {thingId}";

    public const string FailedGetParentResource = "Failed to get parent resource.";

    public const string FailedAddParentResource = "Failed to add parent resource to the queue.";

    public const string NotFoundItem = "QueueItem not found.";

    public const string UnknownAction = "Unknown action.";

    public const string DeleteItemAlreadyExists = "Resource to delete already in queue.";

    public const string InconsistencyItemAlreadyExists = "Device inconsistency not processed already in the queue.";

    public const string LogErrorTemplateWithDetails = "{Location}: {Error} {ErrorDetails}";

    public const string LogErrorTemplate = "{Location}: {Error}";

    public static string JoinErrorMessages(this List<Error> errors)
    {
        return string.Join(" , ", errors.Select(x => x.PublicDescription));
    }

    public static string? NotAllItemsDeleted(int count, int result)
        => "Not all items were deleted from the queue. " +
           $"Expected: {count}, Actual: {result}. ";
}