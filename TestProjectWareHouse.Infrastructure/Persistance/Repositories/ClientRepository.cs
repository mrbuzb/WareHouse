using Microsoft.EntityFrameworkCore;
using TestProjectWareHouse.Application.Interfaces;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Infrastructure.Persistance.Repositories;

public class ClientRepository(AppDbContext _context) : IClientRepository
{
    public async Task AddClientAsync(Client client)
    {
        await _context.Clients.AddAsync(client);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteClientAsync(long id)
    {
        var client = await GetClientByIdAsync(id);
        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Client>> GetAllArchivedClientsAsync()
    {
        return await _context.Clients.Where(x=>x.IsArchive == true).ToListAsync();
    }

    public async Task<List<Client>> GetAllUnArchivedClientsAsync()
    {
        return await _context.Clients.Where(x => x.IsArchive == false).ToListAsync();
    }

    public async Task<Client> GetClientByIdAsync(long id)
    {
        var client =await _context.Clients.FirstOrDefaultAsync(x => x.Id == id);
        if(client is null)
        {
            throw new Exception($"Client with id {id} not found");
        }
        return client;
    }

    public async Task UpdateClientAsync(Client client)
    {
        _context.Clients.Update(client);
        await _context.SaveChangesAsync();
    }
}
