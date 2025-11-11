namespace DAE.IoT.Simulator.Client.Entities.SimulatorEntity;

public static class SimulatorClientUris
{
    public static string SendDDATAUri(string device) => $"devices/{device}/DDATA";

    public static string SendDDEATHUri(string device) => $"devices/{device}/DDEATH";

    public static string GetLastMetricsByDeviceUri(string device) => $"metrics/devices/{device}";
}