using TestProjectWareHouse.Application.Dtos;
using TestProjectWareHouse.Application.Interfaces;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Application.Services;

public class ReceptionResourceService(IReceptionResourceRepository _repo, IBalanceRepository _balanceRepo) : IReceptionResourceService
{
    public async Task AddReceptionResourceAsync(ReceptionResourceCreateDto resource)
    {
        await _repo.AddReceptionResourceAsync(new ReceptionResource
        {
            Amount = resource.Amount,
            MeasurementId = resource.MeasurementId,
            ResursId = resource.ResursId,
        });

        var balance = await _balanceRepo.GetBalanceByMeasurementIdAndResursIdAsync(resource.MeasurementId, resource.ResursId);
        if (balance is not null)
        {
            balance.Amount += resource.Amount;
            await _balanceRepo.UpdateBalanceAsync(balance);
            return;
        }
        await _balanceRepo.AddBalanceAsync(new Balance
        {
            Amount = resource.Amount,
            MeasurementId = resource.MeasurementId,
            ResusrId = resource.ResursId,
        });
    }

    public async Task DeleteReceptionResourceAsync(long resourceId)
    {
        var result = await _repo.DeleteReceptionResourceAsync(resourceId);
        var balance = await _balanceRepo.GetBalanceByMeasurementIdAndResursIdAsync(result.Item2, result.Item1);
        balance!.Amount -= balance.Amount;
        if(balance.Amount <= 0)
        {
            await _balanceRepo.DeleteBalanceAsync(balance.Id);
            return;
        }
        await _balanceRepo.UpdateBalanceAsync(balance);
    }

    public async Task<List<ReceptionResourceDto>> GetAllReceptionResourcesAsync()
    {
        var resources = await _repo.GetAllReceptionResourcesAsync();
        return resources.Select(Converter).ToList();
    }

    public async Task<ReceptionResourceDto> GetReceptionResourceByIdAsync(long resourceId)
    {
        return Converter(await _repo.GetReceptionResourceByIdAsync(resourceId));
    }

    public async Task UpdateReceptionResourceAsync(ReceptionResourceDto resource)
    {
        var resourceEntity = await _repo.GetReceptionResourceByIdAsync(resource.Id);
        resourceEntity.Amount = resource.Amount;
        resourceEntity.ResursId = resource.ResursId;
        resourceEntity.MeasurementId = resource.MeasurementId;
        await _repo.UpdateReceptionResourceAsync(resourceEntity);

    }
    private ReceptionResourceDto Converter(ReceptionResource entity)
    {
        return new ReceptionResourceDto
        {
            ResursId = entity.ResursId,
            MeasurementId = entity.MeasurementId,
            Amount = entity.Amount,
            Id = entity.Id
        };
    }
}
