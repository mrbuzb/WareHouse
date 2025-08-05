using TestProjectWareHouse.Application.Dtos;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Application.Services;

public interface IReceptionResourceService
{
    Task AddReceptionResourceAsync(ReceptionResourceCreateDto resource);
    Task DeleteReceptionResourceAsync(long resourceId);
    Task UpdateReceptionResourceAsync(ReceptionResourceDto resource);
    Task<ReceptionResourceDto> GetReceptionResourceByIdAsync(long resourceId);
    Task<List<ReceptionResourceDto>> GetAllReceptionResourcesAsync();
}