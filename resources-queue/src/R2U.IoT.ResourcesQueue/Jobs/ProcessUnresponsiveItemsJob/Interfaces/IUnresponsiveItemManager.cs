using DTx.Base.Domain.Common;

namespace R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob.Interfaces;

public interface IUnresponsiveItemManager
{
    Task<int> CleanAllUnresponsiveItemsFromQueueAsync(IUnitOfWork unitOfWork);

    void KeepProcessingUnresponsiveItems();
}
