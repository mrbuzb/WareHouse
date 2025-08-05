using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Application.Dtos;

public class BalanceGetDto
{
    public long Id { get; set; }
    public long Amount { get; set; }
    public string Resusrs { get; set; }
    public string Measurement { get; set; }
}
