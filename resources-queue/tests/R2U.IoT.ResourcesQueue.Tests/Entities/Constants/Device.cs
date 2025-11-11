namespace R2U.IoT.ResourcesQueue.Tests.Entities.Constants;

public class Device
{
    public const string Tenant = "dtx";
    private const string AssetGroup = "dtx:studentsresidence:room1";
    private const string Node = "node1";
    private const string DeviceName = "DeviceIotTests1";
    public const string SimulatorDevice = $"{AssetGroup}-{Node}-{DeviceName}";
    public const string SimulatorDeviceTest = "dst:dst:studentsresidence:room1:node1:DeviceIotTests1";
    public const string DittoDevice = $"{Tenant}:{AssetGroup}:{Node}:{DeviceName}";
}