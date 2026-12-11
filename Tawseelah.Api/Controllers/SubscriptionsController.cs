using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Subscription.Command.CreateSubscription;
using Tawseelah.Application.Features.Subscription.Command.RenewSubscription;
using Tawseelah.Application.Features.Subscription.Queries.GetActiveSubscriptionForRider;

namespace Tawseelah.Api.Controllers;

[Route("api/subscriptions")]
[Authorize(Roles = "Rider,Admin")]
public sealed class SubscriptionsController(
    ISender sender,
    ICurrentUserService currentUserService) : ApiController(sender, currentUserService)
{
    [HttpPost]
    [Authorize (Roles ="Admin")]

    public async Task<IActionResult> Create(
        [FromBody] CreateSubscriptionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new CreateSubscriptionCommand(
                request.RiderId,
                request.DiscountPercentage,
                request.ExpiryDate),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return CreatedAtAction(
            nameof(GetActiveForRider),
            new { riderId = request.RiderId },
            new { id = result.Value });
    }

    [HttpPost("{id:guid}/renew")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Renew(
        Guid id,
        [FromBody] RenewSubscriptionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new RenewSubscriptionCommand(id, request.DaysToAdd),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok();
    }

    [HttpGet("rider/{riderId:guid}/active")]
    public async Task<IActionResult> GetActiveForRider(
        Guid riderId,
        CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(riderId);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(
            new GetActiveSubscriptionForRiderQuery(riderId),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }
}

public sealed record CreateSubscriptionRequest(
    Guid RiderId,
    decimal DiscountPercentage,
    DateTimeOffset ExpiryDate);

public sealed record RenewSubscriptionRequest(int DaysToAdd);
