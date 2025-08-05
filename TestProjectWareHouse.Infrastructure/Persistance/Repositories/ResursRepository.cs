using Microsoft.EntityFrameworkCore;
using TestProjectWareHouse.Application.Interfaces;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Infrastructure.Persistance.Repositories;

public class ResursRepository(AppDbContext _context) : IResursRepository

{
    public async Task AddResursAsync(Resurs resurs)
    {
        await _context.Resurses.AddAsync(resurs);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteResursAsync(long id)
    {
        var resurs = await GetResursByIdAsync(id);
        _context.Resurses.Remove(resurs);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Resurs>> GetAllUnArchivedResursesAsync()
    {
        return await _context.Resurses.Where(x=>x.IsArchive == false).ToListAsync();
    }
    public async Task<List<Resurs>> GetAllArchivedResursesAsync()
    {
        return await _context.Resurses.Where(x => x.IsArchive == true).ToListAsync();
    }

    public async Task<Resurs> GetResursByIdAsync(long id)
    {
        var resurs = await _context.Resurses.FirstOrDefaultAsync(x => x.Id == id);
        if (resurs == null)
        {
            throw new Exception($"Resurs with id {id} not found");
        }
        return resurs;
    }

    public async Task UpdateResursAsync(Resurs resurs)
    {
        _context.Resurses.Update(resurs);
        await _context.SaveChangesAsync();
    }
}
