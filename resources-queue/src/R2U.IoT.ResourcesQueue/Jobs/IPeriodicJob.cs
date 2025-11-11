namespace R2U.IoT.ResourcesQueue.Jobs;

public interface IPeriodicJob
{
    Task ProcessAsync();
}