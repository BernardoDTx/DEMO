using R2UT.SparkplugNet.Core.Enumerations;
using R2UT.SparkplugNet.VersionB.Data;

namespace R2UT.IoT.Ingestor.Entities.SparkplugApp.Subscribers;

public sealed record ThingsDataReceived
(
    List<Metric> Metrics,
    string ThingId,
    string AssetGroup,
    string NodeId,
    SparkplugMessageType MessageType,
    string? DeviceIdentifier = null
);
