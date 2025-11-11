namespace DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;

public record DittoPolicy(
    string PolicyId,
    Dictionary<string, DittoPolicyEntry> Entries
);

public record DittoPolicyEntry(
    Dictionary<string, DittoPolicySubject> Subjects,
    Dictionary<string, DittoPolicyResource> Resources
);

public record DittoPolicyResource(
    List<string> Grant,
    List<string> Revoke
);

public record DittoPolicySubject(
    string Type
);