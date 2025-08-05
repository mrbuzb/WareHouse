using TestProjectWareHouse.Application.Dtos;

namespace TestProjectWareHouse.Application.Services;

public interface IMeasurementService
{
    Task AddMeasurementAsync(MeasurementCreateDto measurement);
    Task DeleteMeasurementAsync(long id);
    Task UpdateMeasurementAsync(MeasurementGetDto measurement);
    Task<List<MeasurementGetDto>> GetAllUnArchivedMeasurementsAsync();
    Task<List<MeasurementGetDto>> GetAllArchivedMeasurementsAsync();
    Task<MeasurementGetDto> GetMeasurementsByIdAsync(long id);
}