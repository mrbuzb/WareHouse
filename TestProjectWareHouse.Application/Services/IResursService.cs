using TestProjectWareHouse.Application.Dtos;

namespace TestProjectWareHouse.Application.Services;

public interface IResursService
{
    Task AddResursAsync(ResursCreateDto resurs);
    Task DeleteResursAsync(long id);
    Task UpdateResursAsync(ResursGetDto resurs);
    Task<List<ResursGetDto>> GetAllUnArchivedResursesAsync();
    Task<List<ResursGetDto>> GetAllArchivedResursesAsync();
    Task<ResursGetDto> GetResursByIdAsync(long id);
}