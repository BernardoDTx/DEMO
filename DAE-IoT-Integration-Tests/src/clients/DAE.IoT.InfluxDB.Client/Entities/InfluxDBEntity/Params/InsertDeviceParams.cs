namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;

public record InsertDeviceParams(
    string Measurement,
    string Field,
    object Value,
    string Alias,
    string AssetGroup,
    string Name,
    string NodeId,
    string Thing,
    string Type,
    string MessageType
);