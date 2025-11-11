namespace R2U.IoT.ResourcesQueue.Jobs.ProcessRebirthsJob.Interfaces;

public interface INodeRebirthMonitor
{
    void RefreshLastNodeRebirthsDateTime();

    DateTime GetLastNodeRebirthsDateTime();
}
