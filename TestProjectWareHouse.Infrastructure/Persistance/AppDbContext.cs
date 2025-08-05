using System.Net.NetworkInformation;
using Microsoft.EntityFrameworkCore;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Infrastructure.Persistance;

public class AppDbContext : DbContext
{
    public DbSet<Resurs> Resurses { get; set; }
    public DbSet<Balance> Balances { get; set; }
    public DbSet<ReceptionResource> ReceptionResources { get; set; }
    public DbSet<MainReceptionResource> MainReceptionResources { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Measurement> Measurements { get; set; }


    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
