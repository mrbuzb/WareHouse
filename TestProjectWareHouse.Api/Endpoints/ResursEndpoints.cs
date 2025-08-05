using TestProjectWareHouse.Application.Dtos;
using TestProjectWareHouse.Application.Services;

namespace TestProjectWareHouse.Api.Endpoints;

public static class ResursEndpoints
{
    public static void MapResursEndpoints(this WebApplication app)
    {
        var userGroup = app.MapGroup("/api/resurs")
            .WithTags("ResursManagement");

        userGroup.MapGet("/get-by-id",
        async (long resursId, IResursService _service) =>
        {
            return Results.Ok(await _service.GetResursByIdAsync(resursId));
        })
        .WithName("GetResursById");

        userGroup.MapGet("/get-archived",
        async (IResursService _service) =>
        {
            return Results.Ok(await _service.GetAllArchivedResursesAsync());
        })
        .WithName("GetArchivedResurs");

        userGroup.MapGet("/get-un-archived",
        async (IResursService _service) =>
        {
            return Results.Ok(await _service.GetAllUnArchivedResursesAsync());
        })
        .WithName("GetUnArchivedResurs");

        userGroup.MapPost("/add",
        async (ResursCreateDto resurs, IResursService _service) =>
        {
            await _service.AddResursAsync(resurs);
            return Results.Ok();
        })
        .WithName("AddResurs");

        userGroup.MapPut("/update",
        async (ResursGetDto resurs, IResursService _service) =>
        {
            await _service.UpdateResursAsync(resurs);
            return Results.Ok();
        })
        .WithName("UpdateResurs");

        userGroup.MapDelete("/delete",
        async (long id, IResursService _service) =>
        {
            await _service.DeleteResursAsync(id);
            return Results.Ok();
        })
        .WithName("DeleteResurs");
    }
}
