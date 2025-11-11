namespace R2UT.IoT.Ingestor.Entities.SparkplugApp.Publishers;

public class InconsistentThingEventArgs : EventArgs
{
    public string ThingId { get; set; }

    public string NodeId { get; set; }

    public string AssetGroup { get; set; }

    public string? DeviceIdentifier { get; set; } = null;
}
