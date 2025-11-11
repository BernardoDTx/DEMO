using R2U.IoT.ResourcesQueue.Entities.Data.Enums;

namespace R2U.IoT.ResourcesQueue.Endpoints.ConsistencyResourceEndpoints;

public record DeviceConsistencyRequestBody(
    ConsistencyActions Action,
    Metric? JsonData
);

public record Metric(
    string Name,
    object Value
);
