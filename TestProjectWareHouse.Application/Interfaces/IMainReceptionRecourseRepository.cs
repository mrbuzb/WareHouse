using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Application.Interfaces;

public interface IMainReceptionRecourseRepository
{
    Task AddReceptionResourceAsync(MainReceptionResource resource);
    Task DeleteReceptionResourceAsync(long resourceId);
    Task UpdateReceptionResourceAsync(MainReceptionResource resource);
    Task<MainReceptionResource> GetReceptionResourceByIdAsync(long resourceId);
    Task<List<MainReceptionResource>> GetAllReceptionResourcesAsync();
}
