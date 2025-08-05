using Microsoft.EntityFrameworkCore;
using TestProjectWareHouse.Application.Interfaces;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Infrastructure.Persistance.Repositories;

public class BalanceRepository(AppDbContext _context) : IBalanceRepository
{
    public async Task AddBalanceAsync(Balance balance)
    {
        await _context.Balances.AddAsync(balance);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteBalanceAsync(long id)
    {
        var balance = await GetBalanceByIdAsync(id);
        _context.Balances.Remove(balance);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Balance>> GetAllBalanceAsync()
    {
        return await _context.Balances.Include(x=>x.Resusrs).Include(x=>x.Measurement).ToListAsync();
    }

    public async Task<Balance> GetBalanceByIdAsync(long id)
    {
        var balance =await _context.Balances.FirstOrDefaultAsync(b => b.Id == id);
        if(balance == null)
        {
            throw new Exception($"Balance with id {id} not found");
        }
        return balance;
    }
    public async Task<Balance?> GetBalanceByMeasurementIdAndResursIdAsync(long measurmentId,long resursId)
    {
        return await _context.Balances.FirstOrDefaultAsync(b => b.ResusrId == resursId && b.MeasurementId == measurmentId);
    }

    public async Task UpdateBalanceAsync(Balance balance)
    {
        _context.Balances.Update(balance);
        await _context.SaveChangesAsync();
    }
}
