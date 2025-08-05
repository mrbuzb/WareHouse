namespace TestProjectWareHouse.Application.Dtos;

public class ClientGetDto
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Location { get; set; }
    public bool IsArchive { get; set; }
}
