using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Application.Interfaces;

public interface IBalanceRepository
{
    Task AddBalanceAsync(Balance balance);
    Task DeleteBalanceAsync(long id);
    Task UpdateBalanceAsync(Balance balance);
    Task<Balance?> GetBalanceByMeasurementIdAndResursIdAsync(long measurmentId, long resursId);
    Task<List<Balance>> GetAllBalanceAsync();
    Task<Balance> GetBalanceByIdAsync(long id);
}
