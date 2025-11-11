namespace DAE.IoT.InfluxDB.Client.Entities.InfluxTaskEntity.Params
{
    public class PublishTaskParams
    {
        public string OrgID { get; set; }
        public string Name { get; set; }
        public string Flux { get; set; }
        public string Status { get; set; }
    }
}