namespace DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;

public record DittoAtributes
(
    DittoAttributeProperty Properties,
    DittoAttributeResource Resource,
    DittoAttributeProtocol Protocol,
    List<string> ReferenceKeys,
    References References,
    HealthStatus HealthStatus,
    string Location = null,
    DigitalTwin? DigitalTwin = null
);

public record DittoAttributeResource
(
    string Id,
    string Type
);

public record DittoAttributeProtocol
(
    string Type,
    string DeviceType,
    string Group,
    string Node,
    string? Device
);

public record References
(
     string Group = null,
     string ParentId = null,
     string Node = null
);

public record DittoAttributeProperty
(
    string? Name,
    string? DeviceType,
    string? Description,
    List<string>? Tags,
    List<string>? Groups,
    List<string>? MetricNames,
    int? MetricsCount,
    Dictionary<string, object>? ExtraProps
);

public record HealthStatus
(
    bool Healthy,
    ulong? UnhealthySince
);

public record DigitalTwin
(
    double? PositionX = null,
    double? PositionY = null,
    double? PositionZ = null,
    double? LookAtX = null,
    double? LookAtY = null,
    double? LookAtZ = null,
    double? CameraUpX = null,
    double? CameraUpY = null,
    double? CameraUpZ = null,
    string? DigitalTwinDeviceReferenceId = null,
    string? IFCObjectIdentifier = null
);