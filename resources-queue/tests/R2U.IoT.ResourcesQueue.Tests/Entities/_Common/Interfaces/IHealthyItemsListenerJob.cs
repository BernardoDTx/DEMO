namespace R2U.IoT.ResourcesQueue.Tests.Entities.Common.Interfaces;

public interface IHealthyItemsListenerJob
{
    Task ExecuteAsync(CancellationToken ct = default);
}