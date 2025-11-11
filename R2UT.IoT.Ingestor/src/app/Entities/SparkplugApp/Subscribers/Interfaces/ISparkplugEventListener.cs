namespace R2UT.IoT.Ingestor.Entities.SparkplugApp.Subscribers.Interfaces;

public interface ISparkplugEventListener
{
    Task StartListeningAsync();
}