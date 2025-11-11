using DAE.Authentication.Common.Entities;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using R2U.IoT.ResourcesQueue.Tests.Constants;

namespace R2U.IoT.ResourcesQueue.Tests.Entities;

public class SeedDevices
{
    private static readonly List<string> _scopes = new List<string> { Scope.DevicesRead, Scope.DevicesUpdate, Scope.DevicesDelete, Scope.DevicesCommand };
    private static readonly string _type = "device";
    private static readonly string _namespace = "dtx";
    private static readonly string _group = "dtx";
    private static readonly string _groupId = "5e7fc56d-73d5-47c4-bb71-760537725734";
    private static readonly string _policy = "devices:global";

    public static Resource NodeResource()
    {
        return GenerateDeviceResource(parentId: _groupId, parentName: _group);
    }

    public static Resource DeviceResource(string node = "nodeTest")
    {
        return GenerateDeviceResource(node, parentName: node);
    }

    public static Resource GenerateDeviceResource(string? nodeName = null, string? parentId = null, string? parentName = null)
    {
        var id = $"{Guid.NewGuid()}";
        var commonStr = $"{_namespace}:{_group}";
        (var node, var device) = (nodeName == null) ?
            ($"{commonStr}:nodeTest-{id}", null) :
            (nodeName, $"{nodeName}:deviceTest-{id}");

        var name = device ?? node;

        var resource = new Resource
        {
            Id = id,
            Name = name,
            DisplayName = name,
            Type = _type,
            Uris = BuildUris(node, device),
            Scopes = _scopes,
            ParentId = parentId,
            ParentName = parentName,
            Path = parentId + "/" + id
        };

        return resource;
    }

    private static List<string> BuildUris(string node, string? device = null)
    {
        (var name, var parentName) = device == null ? (node, _group) : (device, node);

        var urisList = new List<string>
        {   _namespace,
            $"{_namespace}/{name}",
            $"group/{_group}/{_namespace}",
            $"group/{_group}/{_namespace}/{name}",
            $"parentId/{parentName}/{_namespace}",
            $"parentId/{parentName}/{_namespace}/{name}"
        };

        if (device != null)
        {
            urisList.AddRange(new List<string> {
                $"node/{node}/{_namespace}",
                $"node/{node}/{_namespace}/{device}",
            });
        }

        return urisList;
    }

    public static string GenerateDeviceName(string permission, string operationToPerform, string testType)
    {
        return $"Device{permission}Op{operationToPerform}Test{testType}:{Guid.NewGuid().ToString()[..8]}";
    }

    public static DittoDevice DeviceSeed(DittoDevice dittoDevice)
    {
        return new DittoDevice(
            ThingId: dittoDevice.ThingId,
            PolicyId: _policy,
            Attributes: GetDittoAttributes(dittoDevice),
            Features: new DittoFeature(Metrics: dittoDevice.Features.Metrics)
        );
    }

    private static DittoAtributes GetDittoAttributes(DittoDevice dittoDevice)
    {
        return new DittoAtributes(
            Properties: dittoDevice.Attributes.Properties,
            Resource: dittoDevice.Attributes.Resource,
            Protocol: dittoDevice.Attributes.Protocol,
            HealthStatus: new HealthStatus(
                Healthy: false,
                UnhealthySince: null
            ),
            ReferenceKeys: new List<string> { "devices" },
            References: new References(
                Group: dittoDevice.Attributes.References.Group,
                Node: dittoDevice.Attributes.References.Node,
                ParentId: $"devices:{dittoDevice.Attributes.References.Group}:{dittoDevice.Attributes.References.Node}"
            )
        );
    }

    public static DittoDevice DittoDeviceSeed(string thingId, string node = "node1", string deviceType = "device", string assetgroup = "smarthouse", string resourceId = "resourceId", bool makeUnresponsive = true, bool isHealthy = false)
    {
        var attributes = GetDeviceAttributes(thingId, node, deviceType, assetgroup, resourceId, healthStatus: !makeUnresponsive);
        var features = GetDeviceFeatures(makeUnresponsive: makeUnresponsive);

        return new DittoDevice(
            ThingId: thingId,
            PolicyId: _policy,
            Attributes: attributes,
            Features: new DittoFeature(Metrics: features)
        );
    }

    private static DittoAtributes GetDeviceAttributes(string deviceName, string node, string deviceType, string assetgroup, string resourceId, bool healthStatus = false)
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
            HealthStatus: new HealthStatus(
                Healthy: healthStatus,
                UnhealthySince: null
            ),
    
            ReferenceKeys: new List<string> { "devices" },
            References: new References(
                Group: assetgroup,
                Node: node,
                ParentId: $"devices:{assetgroup}:{node}"
            )
        );
    }

    private static FeatureMetric GetDeviceFeatures(bool makeUnresponsive = true, int allowedInactivityHours = 10)
    {
        Dictionary<string, DittoFeatureProperty>? featureProperties;

        var connectionStatusJson = makeUnresponsive
            ? CreateUnresponsiveConnectionStatus(allowedInactivityHours)
            : CreateNormalConnectionStatus();

        featureProperties = new Dictionary<string, DittoFeatureProperty>
        {
            {
                "connectionStatus", CreateFeature("connectionStatus", connectionStatusJson, 18, "String", null)
            },
            {
                "healthStatus", CreateFeature("healthStatus", true, 19, "Boolean", null)
            },
            {
                "Device Control", CreateDeviceControlFeature()
            }
        };

        return new FeatureMetric(Properties: featureProperties);
    }

    private static DittoFeatureProperty CreateDeviceControlFeature()
    {
        var rebirthValue = new
        {
            name = "Rebirth",
            value = (object?)null,
            valuetype = "Boolean",
            timestamp = 1754560547930L,
            commands = new
            {
                set = new
                {
                    protocol = new
                    {
                        path = "Device Control/Rebirth",
                        datatype = "Boolean"
                    },
                    name = "Set",
                    argumentSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            value = new
                            {
                                title = "Value",
                                type = "boolean"
                            }
                        }
                    }
                }
            }
        };

        var deviceControlValue = new Dictionary<string, object>
        {
            { "Rebirth", rebirthValue }
        };

        return new DittoFeatureProperty(
            Name: "Device Control",
            Value: deviceControlValue,
            ValueType: "Object",
            Alias: 10,
            Commands: null,
            Timestamp: 1754560547930L,
            IsCommand: false,
            ExtendedProps: null
        );
    }

    private static object CreateUnresponsiveConnectionStatus(int allowedInactivityHours)
    {
        var oldTimestamp = DateTime.UtcNow.AddHours(-(allowedInactivityHours + 1));
        var birthTimestamp = DateTime.UtcNow.AddHours(-(allowedInactivityHours + 2));

        return new
        {
            lastBirthAt = new { timestamp = GetUnixTimestampForDate(birthTimestamp)},
            lastMetricAt = new { timestamp = GetUnixTimestampForDate(oldTimestamp)},
            lastDeathAt = (object?)null,
            status = "Connected"
        };
    }

    private static long GetUnixTimestampForDate(DateTime date)
        => new DateTimeOffset(date).ToUnixTimeMilliseconds();

    private static object CreateNormalConnectionStatus()
    {
        return new
        {
            lastBirthAt = new { timestamp = GetUnixTimestampForDate(DateTime.UtcNow.AddHours(-1)) },
            lastMetricAt = new { timestamp = GetUnixTimestampForDate(DateTime.UtcNow.AddMinutes(-5)) },
            lastDeathAt = (object?)null,
            status = "Connected"
        };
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
}