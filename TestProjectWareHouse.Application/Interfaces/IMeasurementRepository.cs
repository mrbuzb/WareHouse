using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Application.Interfaces;

public interface IMeasurementRepository
{
    Task AddMeasurementAsync(Measurement measurement);
    Task DeleteMeasurementAsync(long id);
    Task UpdateMeasurementAsync(Measurement measurement);
    Task<List<Measurement>> GetAllUnArchivedMeasurementsAsync();
    Task<List<Measurement>> GetAllArchivedMeasurementsAsync();
    Task<Measurement> GetMeasurementByIdAsync(long id);
}
