namespace TestProjectWareHouse.Domain.Entities;

public class ReceptionResource
{
    public long Id { get; set; }
    public long Amount { get; set; }
    public long ResursId { get; set; }
    public Resurs Resurs { get; set; }
    public long MeasurementId { get; set; }
    public Measurement Measurement { get; set; }
    public long MainReceptionResourceId { get; set; }
    public MainReceptionResource MainReceptionResource { get; set; }
}
