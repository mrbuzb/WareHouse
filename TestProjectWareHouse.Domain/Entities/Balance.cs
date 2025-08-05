namespace TestProjectWareHouse.Domain.Entities;

public class Balance
{
    public long Id { get; set; }
    public long Amount { get; set; }
    public long ResusrId { get; set; }
    public Resurs Resusrs { get; set; }
    public long MeasurementId { get; set; }
    public Measurement Measurement { get; set; }
}
