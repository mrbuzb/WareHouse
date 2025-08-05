using TestProjectWareHouse.Application.Dtos;
using TestProjectWareHouse.Application.Interfaces;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Application.Services;

public class MainReceptionRecourseService(IMainReceptionRecourseRepository _repo, IBalanceRepository _balanceRepo) : IMainReceptionRecourseService
{
    public async Task AddReceptionResourceAsync(MainReceptionRecourseCreateDto resourceDto)
    {
        await _repo.AddReceptionResourceAsync(Converter(resourceDto));

        foreach (var resource in resourceDto.Resources)
        {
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

    }

    public async Task DeleteReceptionResourceAsync(long resourceId)
    {
        var mainReceptionRecource = await _repo.GetReceptionResourceByIdAsync(resourceId);
        foreach (var resource in mainReceptionRecource.Resources)
        {
            var balance = await _balanceRepo.GetBalanceByMeasurementIdAndResursIdAsync(resource.MeasurementId, resource.ResursId);
            balance!.Amount -= balance.Amount;
            if (balance.Amount <= 0)
            {
                await _balanceRepo.DeleteBalanceAsync(balance.Id);
                return;
            }
            await _balanceRepo.UpdateBalanceAsync(balance);
        }
        await _repo.DeleteReceptionResourceAsync(resourceId);
    }

    public Task<List<MainReceptionRecourseCreateDto>> GetAllReceptionResourcesAsync()
    {
        throw new NotImplementedException();
    }

    public Task<MainReceptionRecourseCreateDto> GetReceptionResourceByIdAsync(long resourceId)
    {
        throw new NotImplementedException();
    }

    public Task UpdateReceptionResourceAsync(MainReceptionRecourseCreateDto resource)
    {
        throw new Exception();
    }

    private MainReceptionResource Converter(MainReceptionRecourseCreateDto entity)
    {
        return new MainReceptionResource()
        {
            Date = entity.Date,
            Number = entity.Number,
            Resources = entity.Resources.Select(Converter).ToList(),
        };
    }


    private ReceptionResource Converter(ReceptionResourceCreateDto entity)
    {
        return new ReceptionResource
        {
            Amount = entity.Amount,
            MeasurementId = entity.MeasurementId,
            ResursId = entity.ResursId,
        };
    }
}
