using DAE.IoT.Integration.Tests.Constants;

namespace DAE.IoT.Integration.Tests.Builders.Points;

public static class InfluxPointBuilder
{
    private const string _undefined = "N/A";

    public static List<(string key, string value)> BuildDeathPoint(string deviceId)
    {
        return BuildBirthOrDeathPoint(deviceId, MessageType.DDEATH);
    }

    public static List<(string key, string value)> BuildBirthPoint(string deviceId)
    {
        return BuildBirthOrDeathPoint(deviceId, MessageType.DBIRTH);
    }

    private static List<(string key, string value)> BuildBirthOrDeathPoint(string deviceId , string messageType)
    {
        var points = new List<(string name, string value)>
        {
            ("Field", _undefined),
            ("Value", _undefined),
            ("alias", _undefined),
            ("group", $"{deviceId.Split('-')[0]}"),
            ("messageType", messageType),
            ("name", _undefined),
            ("nodeId", $"{Device.Namespace}:{deviceId.Split('-')[0]}:{deviceId.Split('-')[1]}"),
            ("thing", $"{Device.Namespace}:{deviceId.Replace('-', ':')}"),
            ("type", _undefined)
        };

        return points;
    }
}