using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Application.Interfaces;

public interface IClientRepository
{
    Task AddClientAsync(Client client);
    Task DeleteClientAsync(long id);
    Task UpdateClientAsync(Client client);
    Task<List<Client>> GetAllUnArchivedClientsAsync();
    Task<List<Client>> GetAllArchivedClientsAsync();
    Task<Client> GetClientByIdAsync(long id);
}
