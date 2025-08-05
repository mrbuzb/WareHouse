using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Application.Interfaces;

public interface IReceptionResourceRepository
{
    Task AddReceptionResourceAsync(ReceptionResource resource);
    Task<(long, long,long)> DeleteReceptionResourceAsync(long resourceId);
    Task UpdateReceptionResourceAsync(ReceptionResource resource);
    Task<ReceptionResource> GetReceptionResourceByIdAsync(long resourceId);
    Task<List<ReceptionResource>> GetAllReceptionResourcesAsync();
}
