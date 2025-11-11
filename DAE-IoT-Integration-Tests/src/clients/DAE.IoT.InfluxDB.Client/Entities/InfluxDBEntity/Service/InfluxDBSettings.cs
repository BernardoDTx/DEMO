namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;

public class InfluxDBSettings
{
    public string Url { get; set; } = null!;
    public string Token { get; set; } = null!;
    public string Org { get; set; } = null!;
    public string Bucket { get; set; } = null!;
}
