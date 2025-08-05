namespace TestProjectWareHouse.Domain.Entities;

public class ShippingDocument
{
    public long Id { get; set; }
    public long Number { get; set; }
    public bool Condition { get; set; }
    public DateTime Date { get; set; }

    public long ClientId { get; set; }
    public Client Client { get; set; }
}
