namespace DAE.IoT.Integration.Tests.Constants;

public static class MetricAliasMap
{
    public const string DeviceControlRebirth = "Device Control/Rebirth";

    public static readonly Dictionary<int, string> SimulatorKnownMetrics = new()
    {
        { 1, "Temperature" },
        { 2, "Humidity" },
        { 3, "Wind Force" },
        { 4, "Brightness" },
        { 5, "IsRecording" },
        { 6, "IsDetectingMovement" },
        { 7, DeviceControlRebirth }
    };
}