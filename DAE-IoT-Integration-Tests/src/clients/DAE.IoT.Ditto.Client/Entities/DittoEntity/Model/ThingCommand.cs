using Newtonsoft.Json;

namespace DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;

public record ThingCommand(
    string Name,
    string? DataType,
    string MetricId,
    object? Value
);

public record SingleCommandRequestBody(
    string? MetricId,
    string? Name,
    object? Value
);

public record BulkCommandRequestBody
(
    string PropPath,
    string PropValue,
    string Name,
    object? Value
);

public class CommandRequestList
{
    public CommandRequestList(List<CommandRequestBody> commands)
    {
        Commands = commands;
    }

    [JsonProperty("commands")]
    public List<CommandRequestBody> Commands { get; set; }
}

public record CommandRequestBody
(
    string ThingId,
    string Name,
    string MetricId,
    object? Value
);