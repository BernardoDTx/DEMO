namespace DAE.IoT.Manager.Client.Helpers;

public record ManagerError(
    int status,
    string title,
    string? description,
    string? href
);