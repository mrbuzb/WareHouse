using Microsoft.EntityFrameworkCore;
using TestProjectWareHouse.Application.Interfaces;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Infrastructure.Persistance.Repositories;

public class MeasurementRepository(AppDbContext _context) : IMeasurementRepository
{
    public async Task AddMeasurementAsync(Measurement measurement)
    {
        await _context.Measurements.AddAsync(measurement);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteMeasurementAsync(long id)
    {
        var measurement = await GetMeasurementByIdAsync(id);
        _context.Measurements.Remove(measurement);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Measurement>> GetAllArchivedMeasurementsAsync()
    {
        return await _context.Measurements.Where(x => x.IsArchive == true).ToListAsync();
    }

    public async Task<List<Measurement>> GetAllUnArchivedMeasurementsAsync()
    {
        return await _context.Measurements.Where(x => x.IsArchive == false).ToListAsync();
    }

    public async Task<Measurement> GetMeasurementByIdAsync(long id)
    {
        var measurement = await _context.Measurements.FirstOrDefaultAsync(x => x.Id == id);
        if (measurement == null)
        {
            throw new Exception($"Measurement with id {id} not found");
        }
        return measurement;
    }

    public async Task UpdateMeasurementAsync(Measurement measurement)
    {
        _context.Measurements.Update(measurement);
        await _context.SaveChangesAsync();
    }
}
