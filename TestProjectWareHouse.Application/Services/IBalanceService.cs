using TestProjectWareHouse.Application.Dtos;

namespace TestProjectWareHouse.Application.Services;

public interface IBalanceService
{
    Task<List<BalanceGetDto>> GetAllBalances();
}