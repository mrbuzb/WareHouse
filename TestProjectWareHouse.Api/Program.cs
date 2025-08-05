
using TestProjectWareHouse.Api.Configurations;
using TestProjectWareHouse.Api.Endpoints;
using TestProjectWareHouse.Infrastructure.Persistance;

namespace TestProjectWareHouse.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.ConfigureDataBase();
            builder.Services.ConfigureDependecies();


            var app = builder.Build();


            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.EnsureCreated();
            }


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.MapResursEndpoints();
            app.MapMeasurementEndpoints();
            app.MapClientEndpoints();
            app.MapReceptionResourceEndpoints();
            app.MapControllers();

            app.Run();
        }
    }
}
