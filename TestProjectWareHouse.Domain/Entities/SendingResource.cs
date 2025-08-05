namespace TestProjectWareHouse.Domain.Entities;

public class SendingResource
{
    public long Id { get; set; }
    public long Amount { get; set; }

    public long ResursId { get; set; }
    public Resurs Resurs { get; set; }

    public long MeasurementId { get; set; }
    public Measurement Measurment { get; set; }
}
