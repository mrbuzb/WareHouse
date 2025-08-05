using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Application.Interfaces;

public interface IResursRepository
{
    Task AddResursAsync(Resurs resurs);
    Task DeleteResursAsync(long id);
    Task UpdateResursAsync(Resurs resurs);
    Task<List<Resurs>> GetAllUnArchivedResursesAsync();
    Task<List<Resurs>> GetAllArchivedResursesAsync();
    Task<Resurs> GetResursByIdAsync(long id);
}
