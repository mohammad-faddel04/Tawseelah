using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tawseelah.Application.Features.Vehicle.Command.CreateVehicle;
using Tawseelah.Application.Features.Vehicle.Queries.GetVehicleById;
using Tawseelah.Application.Features.Vehicle.Queries.GetVehiclesByCategory;
using Tawseelah.Application.Abstractions;

namespace Tawseelah.Api.Controllers;

[Route("api/vehicles")]
[Authorize]
public sealed class VehiclesController(
    ISender sender,
    ICurrentUserService currentUserService) : ApiController(sender, currentUserService)
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new GetVehicleByIdQuery(id), cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }

    [HttpGet("by-category/{categoryId:guid}")]
    public async Task<IActionResult> GetByCategory(
        Guid categoryId,
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new GetVehiclesByCategoryQuery(categoryId),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [FromBody] CreateVehicleRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateVehicleCommand(
            request.VehicleCategoryId,
            request.Make,
            request.Model,
            request.LicensePlate,
            request.Color);
        var result = await Sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value },
            new { id = result.Value });
    }
}

public sealed record CreateVehicleRequest(
    Guid VehicleCategoryId,
    string Make,
    string Model,
    string LicensePlate,
    string Color);
