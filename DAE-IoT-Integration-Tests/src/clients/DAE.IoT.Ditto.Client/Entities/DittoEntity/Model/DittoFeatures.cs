namespace DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;

public record DittoFeature(FeatureMetric? Metrics);

public record DittoFeatureProperty(
    string? Name,
    object? Value,
    string? ValueType,
    int? Alias,
    Dictionary<string, DittoCommand>? Commands,
    long? Timestamp,
    bool? IsCommand,
    Dictionary<string, object>? ExtendedProps
);

public record DittoFeatureProtocol(
    string DataType,
    string Path
);

public record DittoCommand(
    DittoFeatureProtocol Protocol,
    string Name,
    object ArgumentSchema
);

public record FeatureMetric(Dictionary<string, DittoFeatureProperty>? Properties);
