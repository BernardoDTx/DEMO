namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Org;

public class TopLevelLinks
{
    public string self { get; set; }
}

public class OrgLinks
{
    public string Buckets { get; set; }
    public string Dashboards { get; set; }
    public string Labels { get; set; }
    public string Logs { get; set; }
    public string Members { get; set; }
    public string Owners { get; set; }
    public string Secrets { get; set; }
    public string Self { get; set; }
    public string Tasks { get; set; }
}

public class Org
{
    public OrgLinks Links { get; set; }
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class OrgResponse
{
    public TopLevelLinks Links { get; set; }
    public List<Org> Orgs { get; set; }
}
