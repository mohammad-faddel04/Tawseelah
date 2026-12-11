using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Payment.Command.CapturePayment;
using Tawseelah.Application.Features.Payment.Command.CreatePayment;
using Tawseelah.Application.Features.Payment.Queries.GetPaymentByRideId;
using Tawseelah.Application.Features.Payment.Queries.GetPaymentHistoryForRider;
using Tawseelah.Application.Features.Rides.Queries;

namespace Tawseelah.Api.Controllers;

[Route("api/payments")]
[Authorize(Roles = "Rider,Admin")]
public sealed class PaymentsController(
    ISender sender,
    ICurrentUserService currentUserService) : ApiController(sender, currentUserService)
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePaymentRequest request,
        CancellationToken cancellationToken)
    {
        var rideAccess = await Sender.Send(
            new GetRideByIdQuery(request.RideId),
            cancellationToken);
        if (rideAccess.IsFailure)
            return HandleFailure(rideAccess);

        var result = await Sender.Send(
            new CreatePaymentCommand(
                request.RideId,
                request.IdempotencyKey),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return CreatedAtAction(
            nameof(GetByRideId),
            new { rideId = request.RideId },
            new { id = result.Value });
    }

    [HttpPost("{rideId:guid}/capture")]
    public async Task<IActionResult> Capture(
        Guid rideId,
        CancellationToken cancellationToken)
    {
        var rideAccess = await Sender.Send(
            new GetRideByIdQuery(rideId),
            cancellationToken);
        if (rideAccess.IsFailure)
            return HandleFailure(rideAccess);

        var result = await Sender.Send(
            new CapturePaymentCommand(rideId),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }

    [HttpGet("ride/{rideId:guid}")]
    public async Task<IActionResult> GetByRideId(
        Guid rideId,
        CancellationToken cancellationToken)
    {
        var rideAccess = await Sender.Send(
            new GetRideByIdQuery(rideId),
            cancellationToken);
        if (rideAccess.IsFailure)
            return HandleFailure(rideAccess);

        var result = await Sender.Send(
            new GetPaymentByRideIdQuery(rideId),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }

    [HttpGet("rider/{riderId:guid}")]
    public async Task<IActionResult> GetHistoryByRiderId(
        Guid riderId,
        CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(riderId);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(
            new GetPaymentHistoryForRiderQuery(riderId),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }
}

public sealed record CreatePaymentRequest(Guid RideId, string IdempotencyKey);
