using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DTx.Base.Common.Misc;
using R2UT.SparkplugNet.Core.Enumerations;

namespace DAE.IoT.Integration.Tests.Entities;

public class SeedDevices
{
    private static readonly string _policy = "devices:global";
    private static readonly string _nodeName = "node1";
    private static readonly string _assetGroup = "dtx";
    private static readonly string _tenantAlias = "dtx";
    public static (string, string, string) GenerateIdentifiers()
    {
        string guidFloor = Guid.NewGuid().ToString()[..16];
        string guidRoom = Guid.NewGuid().ToString()[..16];
        string guidDevice = Guid.NewGuid().ToString()[..16];
        string tenantAlias = "dtx";
        string assetgroup = $"{tenantAlias}:pilot:studentresidence:floor{guidFloor}:room{guidRoom}";
        string node = $"{tenantAlias}:{assetgroup}:nodeTimeseriesTest";
        string thingId = $"{node}:device{guidDevice}";

        return (thingId, node, assetgroup);
    }
    public static string GenerateThingId()
    {
        return $"{_tenantAlias}:{_assetGroup}:{_nodeName}:{Guid.NewGuid().ToString()[..8]}";
    }

    public static DittoDevice DittoDeviceSeed(string thingId, string node = "node1", string deviceType = "device", string assetgroup = "smarthouse", string resourceId = "resourceId")
    {
        var attributes = GetDeviceAttributes(thingId, node, deviceType, assetgroup, resourceId);
        var features = GetDeviceFeatures();
        
        return new DittoDevice(
            ThingId: thingId,
            PolicyId: _policy,
            Attributes: attributes,
            Features: new DittoFeature(Metrics: features)
        );
    }

    private static DittoAtributes GetDeviceAttributes(string deviceName, string node, string deviceType, string assetgroup, string resourceId)
    {
        return new DittoAtributes(
            Properties: new DittoAttributeProperty(
                Name: "deviceName",
                Description: "This is my test device deviceTest.",
                Tags: new List<string> { },
                DeviceType: deviceType,
                Groups: new List<string> { assetgroup },
                MetricNames: new List<string> { "Metting room switch", "Room temperature", "Light Dimming", "Temperature", "Wind Force", "Brightness" },
                MetricsCount: 6,
                ExtraProps: null
            ),
            Resource: new DittoAttributeResource(
                Id: resourceId,
                Type: "device"
            ),
            Protocol: new DittoAttributeProtocol(
                Type: "sparkplug",
                DeviceType: deviceType,
                Group: assetgroup,
                Node: node,
                Device: deviceName
            ),
            ReferenceKeys: new List<string> { "devices" },
            References: new References(
                Group: assetgroup,
                Node: node,
                ParentId: $"devices:{assetgroup}:{node}"
                ),
            HealthStatus: new HealthStatus(Healthy: true, UnhealthySince: null)
        );
    }


    private static FeatureMetric GetDeviceFeatures()
    {
        Dictionary<string, DittoFeatureProperty>? featureProperties;
      
        featureProperties = new Dictionary<string, DittoFeatureProperty>
        {
            {
                "10", CreateFeature("Device Control", false, 10, "Boolean", "Device Control")
            },
            {
                "11", CreateFeature("Meeting room switch", false, 11, "Boolean", "Meeting room switch")
            },
            {
                "12", CreateFeature("Room temperature", 20.11, 12, "Double", null)
            },
            {
                "13", CreateFeature("Light Dimming", null, 13, "Float", "Light Dimming")
            },
            {
                "14", CreateFeature("Temperature", 20.1, 14, "Double", null)
            },
            {
                "15", CreateFeature("Wind Force", 35, 15, "Integer", null)
            },
            {
                "16", CreateFeature("Brightness", 112, 16, "Float", "Brightness")
            },
            {
                "17", CreateFeature("GPS Date & Time synchronized", false, 17, "Boolean", null)
            },
            {
                "connectionStatus", CreateFeature("connectionStatus", "Connected", 18, null , null)
        }
        };

        return new FeatureMetric(Properties: featureProperties);
    }

    private static DittoFeatureProperty CreateFeature(string name, object value, int alias, string? dataType, string path)
    {

        //TODO: initialze commands value

        Dictionary<string, DittoCommand>? commands = new Dictionary<string, DittoCommand>
        {
            {
                "set", new DittoCommand(
                    Protocol: new DittoFeatureProtocol(
                        DataType: dataType,
                        Path: path),
                    Name: "Set",
                    ArgumentSchema: new
                    {
                        type = "object",
                        properties = new
                        {
                            value = new
                            {
                                title = "Value",
                                type = dataType == null? null : dataType.ToLower() == "boolean" ? "boolean" :
                                       dataType.ToLower() == "float" || dataType.ToLower() == "double" ? "number" :
                                       "integer"
                            }
                        }
                    }
                )
            }
            };

        return new DittoFeatureProperty(
            Name: name,
            Value: value,
            ValueType: dataType,
            Alias: alias,
            Commands: path != null ? commands : null,
            Timestamp: 1694790843000,
            IsCommand: path != null,
            ExtendedProps: null
        );
    }

    public static InsertDeviceParams CreateDeviceParams(string thingId, string node, string assetGroup)
    {
        return new InsertDeviceParams(
            "history",
            "Double",
            35,
            "47",
            assetGroup,
            "Wind Force",
            node,
            thingId,
            "Double",
            SparkplugMessageType.DeviceData.ToDescription()
        );
    }
}