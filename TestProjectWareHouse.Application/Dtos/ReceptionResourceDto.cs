using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Application.Dtos;

public class ReceptionResourceDto
{
    public long Id { get; set; }
    public long Amount { get; set; }
    public long ResursId { get; set; }
    public long MeasurementId { get; set; }
}
