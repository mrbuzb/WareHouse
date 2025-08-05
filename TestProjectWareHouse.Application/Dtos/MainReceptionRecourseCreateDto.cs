namespace TestProjectWareHouse.Application.Dtos;

public class MainReceptionRecourseCreateDto
{
    public long Number { get; set; }
    public DateTime Date { get; set; }
    public List<ReceptionResourceCreateDto> Resources { get; set; }
}
