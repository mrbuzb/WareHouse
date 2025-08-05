using TestProjectWareHouse.Application.Dtos;
using TestProjectWareHouse.Application.Services;

namespace TestProjectWareHouse.Api.Endpoints;

public static class MeasurementEndpoints
{
    public static void MapMeasurementEndpoints(this WebApplication app)
    {
        var userGroup = app.MapGroup("/api/measurement")
            .WithTags("MeasurementManagement");

        userGroup.MapGet("/get-by-id",
        async (long measurementId, IMeasurementService _service) =>
        {
            return Results.Ok(await _service.GetMeasurementsByIdAsync(measurementId));
        })
        .WithName("GetMeasurementById");

        userGroup.MapGet("/get-archived",
        async (IMeasurementService _service) =>
        {
            return Results.Ok(await _service.GetAllArchivedMeasurementsAsync());
        })
        .WithName("GetArchivedMeasurements");

        userGroup.MapGet("/get-un-archived",
        async (IMeasurementService _service) =>
        {
            return Results.Ok(await _service.GetAllUnArchivedMeasurementsAsync());
        })
        .WithName("GetUnArchivedMeasurements");

        userGroup.MapPost("/add",
        async (MeasurementCreateDto measurement, IMeasurementService _service) =>
        {
            await _service.AddMeasurementAsync(measurement);
            return Results.Ok();
        })
        .WithName("AddMeasurements");

        userGroup.MapPut("/update",
        async (MeasurementGetDto measurement, IMeasurementService _service) =>
        {
            await _service.UpdateMeasurementAsync(measurement);
            return Results.Ok();
        })
        .WithName("UpdateMeasurement");

        userGroup.MapDelete("/delete",
        async (long id, IMeasurementService _service) =>
        {
            await _service.DeleteMeasurementAsync(id);
            return Results.Ok();
        })
        .WithName("DeleteMeasurement");
    }
}
