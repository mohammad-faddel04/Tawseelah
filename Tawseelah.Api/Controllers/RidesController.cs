using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tawseelah.Application.Features.Rides.Commands.AcceptRide;
using Tawseelah.Application.Features.Rides.Commands.CancelRide;
using Tawseelah.Application.Features.Rides.Commands.CompleteRide;
using Tawseelah.Application.Features.Rides.Commands.DriverArrive;
using Tawseelah.Application.Features.Rides.Commands.MarkRiderNoShow;
using Tawseelah.Application.Features.Rides.Commands.RateRide;
using Tawseelah.Application.Features.Rides.Commands.RequestRide;
using Tawseelah.Application.Features.Rides.Commands.StartRide;
using Tawseelah.Application.Features.Rides.Queries;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Enums;

namespace Tawseelah.Api.Controllers;

[Route("api/rides")]
[Authorize]
public sealed class RidesController(
    ISender sender,
    ICurrentUserService currentUserService) : ApiController(sender, currentUserService)
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new GetRideByIdQuery(id),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }

    [HttpPost("request")]
    [Authorize(Roles = "Rider")]
    public async Task<IActionResult> RequestRide(
        [FromBody] RequestRideRequest request,
        CancellationToken cancellationToken)
    {
        var command = new RequestRideCommand(
            request.PickupLatitude,
            request.PickupLongitude,
            request.PickupAddress,
            request.DropoffLatitude,
            request.DropoffLongitude,
            request.DropoffAddress,
            request.RequestedCategoryId);
        var result = await Sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value },
            new { id = result.Value });
    }

    [HttpPost("{id:guid}/accept")]
    [Authorize(Roles = "Driver")]
    public async Task<IActionResult> Accept(
        Guid id,
        [FromBody] AcceptRideRequest request,
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new AcceptRideCommand(id, request.VehicleId),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok();
    }

    [HttpPost("{id:guid}/arrive")]
    [Authorize(Roles = "Driver")]
    public async Task<IActionResult> Arrive(Guid id, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new DriverArriveCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok();
    }

    [HttpPost("{id:guid}/start")]
    [Authorize(Roles = "Driver")]
    public async Task<IActionResult> Start(Guid id, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new StartRideCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok();
    }

    [HttpPost("{id:guid}/complete")]
    [Authorize(Roles = "Driver")]
    public async Task<IActionResult> Complete(Guid id, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new CompleteRideCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok();
    }

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Roles = "Rider,Driver")]
    public async Task<IActionResult> Cancel(
        Guid id,
        [FromBody] CancelRideRequest request,
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new CancelRideCommand(id, request.Reason),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok();
    }

    [HttpPost("{id:guid}/no-show")]
    [Authorize(Roles = "Driver")]
    public async Task<IActionResult> MarkRiderNoShow(Guid id, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new MarkRiderNoShowCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }

    [HttpPost("{id:guid}/rate")]
    [Authorize(Roles = "Rider,Driver")]
    public async Task<IActionResult> Rate(
        Guid id,
        [FromBody] RateRideRequest request,
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new RateRideCommand(id, request.Stars),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(new { id = result.Value });
    }
}

public sealed record RequestRideRequest(
    double PickupLatitude,
    double PickupLongitude,
    string PickupAddress,
    double DropoffLatitude,
    double DropoffLongitude,
    string DropoffAddress,
    Guid RequestedCategoryId);

public sealed record AcceptRideRequest(Guid VehicleId);

public sealed record CancelRideRequest(CancellationReason Reason);

public sealed record RateRideRequest(int Stars);
