namespace TestProjectWareHouse.Domain.Entities;

public class MainReceptionResource
{
    public long Number { get; set; }
    public DateTime Date { get; set; }
    public List<ReceptionResource> Resources { get; set; }
}
