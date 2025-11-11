namespace DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;

public record DittoDevice(
    string ThingId,
    string PolicyId,
    DittoAtributes Attributes,
    DittoFeature Features
);