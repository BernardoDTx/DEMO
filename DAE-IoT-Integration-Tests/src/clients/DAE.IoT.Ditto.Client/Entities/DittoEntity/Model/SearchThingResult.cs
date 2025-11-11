namespace DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;

public record SearchThingResult<TDittoThing>(int NextPageOffset, string? Cursor, List<TDittoThing>? Items = null);