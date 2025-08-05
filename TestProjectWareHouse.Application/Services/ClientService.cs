using TestProjectWareHouse.Application.Dtos;
using TestProjectWareHouse.Application.Interfaces;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Application.Services;

public class ClientService(IClientRepository _repo) : IClientService
{
    public async Task AddClientAsync(ClientCreateDto client)
    {
        await _repo.AddClientAsync(new Client { IsArchive = false, Location = client.Location, Name = client.Name });
    }

    public async Task DeleteClientAsync(long id)
    {
        await _repo.DeleteClientAsync(id);
    }

    public async Task<List<ClientGetDto>> GetAllArchivedClientsAsync()
    {
        var clients =await _repo.GetAllArchivedClientsAsync();
        return clients.Select(Converter).ToList();
    }

    public async Task<List<ClientGetDto>> GetAllUnArchivedClientsAsync()
    {
        var clients = await _repo.GetAllUnArchivedClientsAsync();
        return clients.Select(Converter).ToList();
    }

    public async Task<ClientGetDto> GetClientByIdAsync(long id)
    {
        return Converter(await _repo.GetClientByIdAsync(id));
    }

    public async Task UpdateClientAsync(ClientGetDto client)
    {
        var clientEntity =await _repo.GetClientByIdAsync(client.Id);
        clientEntity.Location = client.Location;
        clientEntity.Name = client.Name;
        clientEntity.IsArchive = client.IsArchive;
        await _repo.UpdateClientAsync(clientEntity);
    }
    private ClientGetDto Converter(Client client)
    {
        return new ClientGetDto
        {
            IsArchive = client.IsArchive,
            Id = client.Id,
            Location = client.Location,
            Name = client.Name
        };
    }
        
        
    }
