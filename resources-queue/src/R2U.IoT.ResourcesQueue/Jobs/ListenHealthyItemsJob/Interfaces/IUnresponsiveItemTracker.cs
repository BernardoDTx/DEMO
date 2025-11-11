namespace R2U.IoT.ResourcesQueue.Jobs.ListenHealthyItemsJob.Interfaces;

public interface IUnresponsiveItemTracker
{
    bool ExistUnresponsiveItemsToProcess();
}