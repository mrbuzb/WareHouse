using TestProjectWareHouse.Application.Dtos;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Application.Services;

public interface IClientService
{
    Task AddClientAsync(ClientCreateDto client);
    Task DeleteClientAsync(long id);
    Task UpdateClientAsync(ClientGetDto client);
    Task<List<ClientGetDto>> GetAllUnArchivedClientsAsync();
    Task<List<ClientGetDto>> GetAllArchivedClientsAsync();
    Task<ClientGetDto> GetClientByIdAsync(long id);
}