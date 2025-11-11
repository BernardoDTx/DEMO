namespace R2UT.IoT.Manager.Entities.Common;

public record ThingMetric(string Name, string MetricId, string? DataType, object? Value, bool? IsCommand, Dictionary<string, object>? ExtendedProps);