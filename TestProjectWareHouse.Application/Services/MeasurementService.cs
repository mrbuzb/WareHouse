using System.Diagnostics.Metrics;
using TestProjectWareHouse.Application.Dtos;
using TestProjectWareHouse.Application.Interfaces;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Application.Services;

public class MeasurementService(IMeasurementRepository _repo) : IMeasurementService
{
    public async Task AddMeasurementAsync(MeasurementCreateDto measurement)
    {
        await _repo.AddMeasurementAsync(new Measurement { Name = measurement.Name, IsArchive = false });
    }

    public async Task DeleteMeasurementAsync(long id)
    {
         await _repo.DeleteMeasurementAsync(id);
    }

    public async Task<List<MeasurementGetDto>> GetAllArchivedMeasurementsAsync()
    {
        var measurements = await _repo.GetAllArchivedMeasurementsAsync();
        return measurements.Select(Converter).ToList();
    }

    public async Task<List<MeasurementGetDto>> GetAllUnArchivedMeasurementsAsync()
    {
        var measurements = await _repo.GetAllUnArchivedMeasurementsAsync();
        return measurements.Select(Converter).ToList();
    }

    public async Task<MeasurementGetDto> GetMeasurementsByIdAsync(long id)
    {
        return Converter(await _repo.GetMeasurementByIdAsync(id));
    }

    public async Task UpdateMeasurementAsync(MeasurementGetDto measurement)
    {
        var measurementEntity = await _repo.GetMeasurementByIdAsync(measurement.Id);
        measurementEntity.IsArchive = measurement.IsArchive;
        measurementEntity.Name = measurement.Name;
        await _repo.UpdateMeasurementAsync(measurementEntity);
    }
    private MeasurementGetDto Converter(Measurement measurement)
    {
        return new MeasurementGetDto
        {
            Name = measurement.Name,
            IsArchive = measurement.IsArchive,
            Id = measurement.Id,
        };
    }

}

