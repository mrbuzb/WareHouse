using TestProjectWareHouse.Application.Dtos;
using TestProjectWareHouse.Application.Services;
using TestProjectWareHouse.Domain.Entities;

namespace TestProjectWareHouse.Api.Endpoints;

public static class ReceptionResourceEndpoints
{
    public static void MapReceptionResourceEndpoints(this WebApplication app)
    {
        var userGroup = app.MapGroup("/api/receptionResource")
            .WithTags("ReceptionResourceManagement");

        userGroup.MapGet("/get-by-id",
        async (long Id, IReceptionResourceService _service) =>
        {
            return Results.Ok(await _service.GetReceptionResourceByIdAsync(Id));
        })
        .WithName("GetReceptionResourceById");

        userGroup.MapGet("/get-all",
        async (IReceptionResourceService _service) =>
        {
            return Results.Ok(await _service.GetAllReceptionResourcesAsync());
        })
        .WithName("GetAllReceptionResource");

        userGroup.MapPost("/add",
        async (ReceptionResourceCreateDto receptionResource, IReceptionResourceService _service) =>
        {
            await _service.AddReceptionResourceAsync(receptionResource);
            return Results.Ok();
        })
        .WithName("AddReceptionResource");

        userGroup.MapPut("/update",
        async (ReceptionResourceDto resurs, IReceptionResourceService _service) =>
        {
            await _service.UpdateReceptionResourceAsync(resurs);
            return Results.Ok();
        })
        .WithName("UpdateReceptionResource");

        userGroup.MapDelete("/delete",
        async (long id, IReceptionResourceService _service) =>
        {
            await _service.DeleteReceptionResourceAsync(id);
            return Results.Ok();
        })
        .WithName("DeleteReceptionResource");
    }
}
