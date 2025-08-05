using Microsoft.EntityFrameworkCore;
using TestProjectWareHouse.Application.Interfaces;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Infrastructure.Persistance.Repositories;

public class MainReceptionRecourseRepository(AppDbContext _context) : IMainReceptionRecourseRepository
{
    public async Task AddReceptionResourceAsync(MainReceptionResource resource)
    {
        await _context.MainReceptionResources.AddAsync(resource);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteReceptionResourceAsync(long resourceId)
    {
        var resource = await GetReceptionResourceByIdAsync(resourceId);
        _context.MainReceptionResources.Remove(resource);
        await _context.SaveChangesAsync();
    }

    public async Task<List<MainReceptionResource>> GetAllReceptionResourcesAsync()
    {
        return await _context.MainReceptionResources.ToListAsync();
    }

    public async Task<MainReceptionResource> GetReceptionResourceByIdAsync(long resourceId)
    {
        var resource = await _context.MainReceptionResources.FirstOrDefaultAsync(x => x.Number == resourceId);
        if (resource is null)
        {
            throw new Exception($"Resource with id {resourceId} not found");
        }
        return resource;
    }

    public async Task UpdateReceptionResourceAsync(MainReceptionResource resource)
    {
        _context.MainReceptionResources.Update(resource);
        await _context.SaveChangesAsync();
    }
}
