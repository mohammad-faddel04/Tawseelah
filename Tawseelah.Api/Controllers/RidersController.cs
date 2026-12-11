using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rider.Command.AddFundsToWallet;
using Tawseelah.Application.Features.Rider.Command.AddPaymentMethod;
using Tawseelah.Application.Features.Rider.Command.DeductFundsFromWallet;
using Tawseelah.Application.Features.Rider.Command.RegisterRider;
using Tawseelah.Application.Features.Rider.Command.SetDefaultPaymentMethod;
using Tawseelah.Application.Features.Rider.Queries.GetRiderById;
using Tawseelah.Application.Features.Rider.Queries.GetRiderPaymentMethods;
using Tawseelah.Application.Features.Rider.Queries.GetRiderWalletOverview;
using Tawseelah.Application.Features.Rides.Queries;

namespace Tawseelah.Api.Controllers;

[Route("api/riders")]
[Authorize]
public sealed class RidersController(
    ISender sender,
    ICurrentUserService currentUserService) : ApiController(sender, currentUserService)
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(new GetRiderByIdQuery(id), cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}/wallet")]
    public async Task<IActionResult> GetWallet(Guid id, CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(new GetRiderWalletOverviewQuery(id), cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}/payment-methods")]
    public async Task<IActionResult> GetPaymentMethods(Guid id, CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(new GetRiderPaymentMethodsQuery(id), cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}/active-ride")]
    public async Task<IActionResult> GetActiveRide(Guid id, CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(new GetActiveRideForRiderQuery(id), cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}/ride-history")]
    public async Task<IActionResult> GetRideHistory(Guid id, CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(new GetRideHistoryForRiderQuery(id), cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRiderRequest request,
        CancellationToken cancellationToken)
    {
        var riderId = Guid.NewGuid();
        var command = new RegisterRiderCommand(
            riderId,
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber);
        var result = await Sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return CreatedAtAction(
            nameof(GetById),
            new { id = riderId },
            new { id = riderId });
    }

    [HttpPost("{id:guid}/wallet/add-funds")]
    [Authorize (Roles ="Admin")]
    public async Task<IActionResult> AddFunds(
        Guid id,
        [FromBody] AddFundsToWalletRequest request,
        CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(
            new AddFundsToWalletCommand(id, request.Amount),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok();
    }

    [HttpPost("{id:guid}/wallet/deduct-funds")]
    public async Task<IActionResult> DeductFunds(
        Guid id,
        [FromBody] DeductFundsFromWalletRequest request,
        CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(
            new DeductFundsFromWalletCommand(id, request.Amount),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok();
    }

    [HttpPost("{id:guid}/payment-methods")]
    public async Task<IActionResult> AddPaymentMethod(
        Guid id,
        [FromBody] AddPaymentMethodRequest request,
        CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(
            new AddPaymentMethodCommand(id, request.Token, request.Last4Digits),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok();
    }

    [HttpPatch("{id:guid}/payment-methods/default")]
    public async Task<IActionResult> SetDefaultPaymentMethod(
        Guid id,
        [FromBody] SetDefaultPaymentMethodRequest request,
        CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(
            new SetDefaultPaymentMethodCommand(id, request.PaymentMethodId),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return NoContent();
    }
}

public sealed record RegisterRiderRequest(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber);

public sealed record AddFundsToWalletRequest(decimal Amount);

public sealed record DeductFundsFromWalletRequest(decimal Amount);

public sealed record AddPaymentMethodRequest(string Token, string Last4Digits);

public sealed record SetDefaultPaymentMethodRequest(Guid PaymentMethodId);
