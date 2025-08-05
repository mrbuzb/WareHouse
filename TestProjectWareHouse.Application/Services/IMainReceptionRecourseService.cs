using TestProjectWareHouse.Application.Dtos;

namespace TestProjectWareHouse.Application.Services;

public interface IMainReceptionRecourseService
{
    Task AddReceptionResourceAsync(MainReceptionRecourseCreateDto resource);
    Task DeleteReceptionResourceAsync(long resourceId);
    Task UpdateReceptionResourceAsync(MainReceptionRecourseCreateDto resource);
    Task<MainReceptionRecourseCreateDto> GetReceptionResourceByIdAsync(long resourceId);
    Task<List<MainReceptionRecourseCreateDto>> GetAllReceptionResourcesAsync();
}
