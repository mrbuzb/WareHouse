using TestProjectWareHouse.Application.Dtos;
using TestProjectWareHouse.Application.Interfaces;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Application.Services;

public class BalanceService(IBalanceRepository _repo) : IBalanceService
{
    public async Task<List<BalanceGetDto>> GetAllBalances()
    {
        var balance =  await _repo.GetAllBalanceAsync();
        return balance.Select(Converter).ToList();
    }
    private BalanceGetDto Converter(Balance entity)
    {
        return new BalanceGetDto
        {
            Amount = entity.Amount,
            Id = entity.Id,
            Measurement = entity.Measurement.Name,
            Resusrs = entity.Resusrs.Name,
        };
    }
}
