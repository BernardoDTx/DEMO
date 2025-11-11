namespace DAE.IoT.Ditto.Client.Helpers;

public record DittoError(
    int status,
    string error,
    string message,
    string? description,
    string? href
);