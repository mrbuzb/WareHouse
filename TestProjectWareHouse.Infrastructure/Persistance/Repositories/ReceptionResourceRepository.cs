using System.Diagnostics.Metrics;
using Microsoft.EntityFrameworkCore;
using TestProjectWareHouse.Application.Interfaces;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Infrastructure.Persistance.Repositories;

public class ReceptionResourceRepository(AppDbContext _context) : IReceptionResourceRepository
{
    public async Task AddReceptionResourceAsync(ReceptionResource resource)
    {
        await _context.ReceptionResources.AddAsync(resource);
        await _context.SaveChangesAsync();
    }

    public async Task<(long,long,long)> DeleteReceptionResourceAsync(long resourceId)
    {
        var resource = await GetReceptionResourceByIdAsync(resourceId);
        _context.ReceptionResources.Remove(resource);
        await _context.SaveChangesAsync();
        return (resource.ResursId,resource.MeasurementId,resource.Amount);
    }

    public Task<List<ReceptionResource>> GetAllReceptionResourcesAsync()
    {
        return _context.ReceptionResources.ToListAsync();
    }

    public async Task<ReceptionResource> GetReceptionResourceByIdAsync(long resourceId)
    {
        var resource = await _context.ReceptionResources.FirstOrDefaultAsync(x=>x.Id == resourceId);
        if (resource is null)
        {
            throw new Exception($"Resource with id {resourceId} not found");
        }
        return resource;
    }

    public async Task UpdateReceptionResourceAsync(ReceptionResource resource)
    {
        _context.ReceptionResources.Update(resource);
        await _context.SaveChangesAsync();
    }
}
