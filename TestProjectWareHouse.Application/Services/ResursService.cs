using TestProjectWareHouse.Application.Dtos;
using TestProjectWareHouse.Application.Interfaces;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Application.Services;

public class ResursService(IResursRepository _repo) : IResursService
{
    public async Task AddResursAsync(ResursCreateDto resurs)
    {
        await _repo.AddResursAsync(new Resurs { Name = resurs.Name, IsArchive = false });
    }

    public async Task DeleteResursAsync(long id)
    {
        await _repo.DeleteResursAsync(id);
    }

    public async Task<List<ResursGetDto>> GetAllArchivedResursesAsync()
    {
        var resurses =await _repo.GetAllArchivedResursesAsync();
        return resurses.Select(Converter).ToList();
    }

    public async Task<List<ResursGetDto>> GetAllUnArchivedResursesAsync()
    {
        var resurses = await _repo.GetAllUnArchivedResursesAsync();
        return resurses.Select(Converter).ToList();
    }

    public async Task<ResursGetDto> GetResursByIdAsync(long id)
    {
        return Converter(await _repo.GetResursByIdAsync(id));
    }

    public async Task UpdateResursAsync(ResursGetDto resurs)
    {
        var resursEntity =await _repo.GetResursByIdAsync(resurs.Id);
        resursEntity.IsArchive = resurs.IsArchive;
        resursEntity.Name = resurs.Name;
        await _repo.UpdateResursAsync(resursEntity);
    }

    private ResursGetDto Converter(Resurs resurs)
    {
        return new ResursGetDto
        {
            Name = resurs.Name,
            IsArchive = resurs.IsArchive,
            Id = resurs.Id,
        };
    }
}
