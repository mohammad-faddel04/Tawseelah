using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.VehicleCategory.Command.ActivateVehicleCategory;
using Tawseelah.Application.Features.VehicleCategory.Command.CreateVehicleCategory;
using Tawseelah.Application.Features.VehicleCategory.Command.DeactivateVehicleCategory;
using Tawseelah.Application.Features.VehicleCategory.Command.UpdateVehicleCategoryPricing;
using Tawseelah.Application.Features.VehicleCategory.Queries.GetAllVehicleCategories;
using Tawseelah.Application.Features.Rider.Queries.GetAvailableVehicleCategories;
using Tawseelah.Application.Features.VehicleCategory.Queries.GetVehicleCategoryById;

namespace Tawseelah.Api.Controllers;

[Route("api/vehicle-categories")]
public sealed class VehicleCategoriesController(
    ISender sender,
    ICurrentUserService currentUserService) : ApiController(sender, currentUserService)
{
    [HttpGet]
    public async Task<IActionResult> GetAvailable(CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new GetAvailableVehicleCategoriesQuery(), cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : HandleFailure(result);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new GetAllVehicleCategoriesQuery(), cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : HandleFailure(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new GetVehicleCategoryByIdQuery(id), cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : HandleFailure(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [FromBody] CreateVehicleCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateVehicleCategoryCommand(
            request.Name,
            request.BaseFare,
            request.PricePerKm,
            request.PricePerMinute);

        var result = await Sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value },
            new { id = result.Value });
    }

    [HttpPut("{id:guid}/pricing")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdatePricing(
        Guid id,
        [FromBody] UpdateVehicleCategoryPricingRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateVehicleCategoryPricingCommand(
            id,
            request.BaseFare,
            request.PricePerKm,
            request.PricePerMinute);

        var result = await Sender.Send(command, cancellationToken);

        return result.IsSuccess ? NoContent() : HandleFailure(result);
    }

    [HttpPatch("{id:guid}/activate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new ActivateVehicleCategoryCommand(id), cancellationToken);

        return result.IsSuccess ? NoContent() : HandleFailure(result);
    }

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new DeactivateVehicleCategoryCommand(id), cancellationToken);

        return result.IsSuccess ? NoContent() : HandleFailure(result);
    }
}

public sealed record CreateVehicleCategoryRequest(
    string Name,
    decimal BaseFare,
    decimal PricePerKm,
    decimal PricePerMinute);

public sealed record UpdateVehicleCategoryPricingRequest(
    decimal BaseFare,
    decimal PricePerKm,
    decimal PricePerMinute);