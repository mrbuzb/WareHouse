using TestProjectWareHouse.Application.Dtos;
using TestProjectWareHouse.Application.Services;

namespace TestProjectWareHouse.Api.Endpoints;

public static class ClientEndpoints
{
    public static void MapClientEndpoints(this WebApplication app)
    {
        var userGroup = app.MapGroup("/api/client")
            .WithTags("ClientManagement");

        userGroup.MapGet("/get-by-id",
        async (long clientId, IClientService _service) =>
        {
            return Results.Ok(await _service.GetClientByIdAsync(clientId));
        })
        .WithName("GetClientById");

        userGroup.MapGet("/get-archived",
        async (IClientService _service) =>
        {
            return Results.Ok(await _service.GetAllArchivedClientsAsync());
        })
        .WithName("GetArchivedClients");

        userGroup.MapGet("/get-un-archived",
        async (IClientService _service) =>
        {
            return Results.Ok(await _service.GetAllUnArchivedClientsAsync());
        })
        .WithName("GetUnArchivedClients");

        userGroup.MapPost("/add",
        async (ClientCreateDto client, IClientService _service) =>
        {
            await _service.AddClientAsync(client);
            return Results.Ok();
        })
        .WithName("AddClient");

        userGroup.MapPut("/update",
        async (ClientGetDto client, IClientService _service) =>
        {
            await _service.UpdateClientAsync(client);
            return Results.Ok();
        })
        .WithName("UpdateClient");

        userGroup.MapDelete("/delete",
        async (long id, IClientService _service) =>
        {
            await _service.DeleteClientAsync(id);
            return Results.Ok();
        })
        .WithName("DeleteClient");
    }
}
