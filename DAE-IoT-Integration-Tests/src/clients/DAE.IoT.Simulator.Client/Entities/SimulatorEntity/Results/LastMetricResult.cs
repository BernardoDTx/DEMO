namespace DAE.IoT.Simulator.Client.Entities.SimulatorEntity.Results;

public record LastMetricResult
(
    string Metric,
    DateTime Timestamp, 
    string Value 
);