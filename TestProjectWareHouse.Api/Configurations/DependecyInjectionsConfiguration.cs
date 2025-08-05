using TestProjectWareHouse.Application.Interfaces;
using TestProjectWareHouse.Application.Services;
using TestProjectWareHouse.Infrastructure.Persistance.Repositories;

namespace TestProjectWareHouse.Api.Configurations;

public static class DependecyInjectionsConfiguration
{
    public static void ConfigureDependecies(this IServiceCollection services)
    {
        services.AddScoped<IResursService, ResursService>();
        services.AddScoped<IResursRepository, ResursRepository>();
        services.AddScoped<IMeasurementService, MeasurementService>();
        services.AddScoped<IMeasurementRepository, MeasurementRepository>();
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<IReceptionResourceService, ReceptionResourceService>();
        services.AddScoped<IReceptionResourceRepository, ReceptionResourceRepository>();
        services.AddScoped<IBalanceService, BalanceService>();
        services.AddScoped<IBalanceRepository, BalanceRepository>();
    }
}
