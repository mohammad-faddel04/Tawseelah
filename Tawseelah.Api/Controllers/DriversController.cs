using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Driver.Command.CashOutEarnings;
using Tawseelah.Application.Features.Driver.Command.ChangeVehicle;
using Tawseelah.Application.Features.Driver.Command.CreateDriver;
using Tawseelah.Application.Features.Driver.Command.GoOffline;
using Tawseelah.Application.Features.Driver.Command.GoOnline;
using Tawseelah.Application.Features.Driver.Command.SuspendDriver;
using Tawseelah.Application.Features.Driver.Command.UpdateComplianceDocuments;
using Tawseelah.Application.Features.Driver.Command.UpdateDriverLocation;
using Tawseelah.Application.Features.Driver.Command.UpdatePhoneNumber;
using Tawseelah.Application.Features.Driver.Queries.GetActiveRideForDriver;
using Tawseelah.Application.Features.Driver.Queries.GetDriverById;
using Tawseelah.Application.Features.Driver.Queries.GetDriverDashboard;
using Tawseelah.Application.Features.Driver.Queries.GetOnlineDrivers;
using Tawseelah.Application.Features.Driver.Queries.GetPendingRideOffersForDriver;

namespace Tawseelah.Api.Controllers;

[Route("api/drivers")]
[Authorize]
public sealed class DriversController(
    ISender sender,
    ICurrentUserService currentUserService) : ApiController(sender, currentUserService)
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(new GetDriverByIdQuery(id), cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }

    [HttpGet("online")]
    [Authorize (Roles ="Admin")]
    public async Task<IActionResult> GetOnline(CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new GetOnlineDriversQuery(), cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}/dashboard")]
    public async Task<IActionResult> GetDashboard(Guid id, CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(new GetDriverDashboardQuery(id), cancellationToken);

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

        var result = await Sender.Send(new GetActiveRideForDriverQuery(id), cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}/pending-offers")]
    public async Task<IActionResult> GetPendingOffers(Guid id, CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(
            new GetPendingRideOffersForDriverQuery(id),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [FromBody] CreateDriverRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateDriverCommand(
            request.AuthId,
            request.FirstName,
            request.LastName,
            request.PhoneNumber,
            request.VehicleId);
        var result = await Sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return CreatedAtAction(
            nameof(GetById),
            new { id = request.AuthId },
            new { id = request.AuthId });
    }

    [HttpPatch("{id:guid}/go-online")]
    public async Task<IActionResult> GoOnline(Guid id, CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(new GoOnlineCommand(id), cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return NoContent();
    }

    [HttpPatch("{id:guid}/go-offline")]
    public async Task<IActionResult> GoOffline(Guid id, CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(new GoOfflineCommand(id), cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return NoContent();
    }

    [HttpPut("{id:guid}/location")]
    public async Task<IActionResult> UpdateLocation(
        Guid id,
        [FromBody] UpdateDriverLocationRequest request,
        CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var command = new UpdateDriverLocationCommand(
            id,
            request.Latitude,
            request.Longitude);
        var result = await Sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return NoContent();
    }

    [HttpPut("{id:guid}/vehicle")]
    public async Task<IActionResult> ChangeVehicle(
        Guid id,
        [FromBody] ChangeDriverVehicleRequest request,
        CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(
            new ChangeVehicleCommand(id, request.NewVehicleId),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return NoContent();
    }

    [HttpPut("{id:guid}/phone-number")]
    public async Task<IActionResult> UpdatePhoneNumber(
        Guid id,
        [FromBody] UpdateDriverPhoneNumberRequest request,
        CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(
            new UpdatePhoneNumberCommand(id, request.NewPhoneNumber),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return NoContent();
    }

    [HttpPut("{id:guid}/compliance-documents")]
    public async Task<IActionResult> UpdateComplianceDocuments(
        Guid id,
        [FromBody] UpdateDriverComplianceDocumentsRequest request,
        CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var command = new UpdateComplianceDocumentsCommand(
            id,
            request.LicenseExpiryDate,
            request.InsuranceExpiryDate);
        var result = await Sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return NoContent();
    }

    [HttpPost("{id:guid}/cash-out")]
    [Authorize (Roles ="Admin")]

    public async Task<IActionResult> CashOut(
        Guid id,
        [FromBody] CashOutEarningsRequest request,
        CancellationToken cancellationToken)
    {
        var accessFailure = RequireOwnerOrAdmin(id);
        if (accessFailure is not null)
            return accessFailure;

        var result = await Sender.Send(
            new CashOutEarningsCommand(id, request.Amount, request.Currency),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok();
    }

    [HttpPatch("{id:guid}/suspend")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Suspend(Guid id, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new SuspendDriverCommand(id), cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return NoContent();
    }
}

public sealed record CreateDriverRequest(
    Guid AuthId,
    string FirstName,
    string LastName,
    string PhoneNumber,
    Guid VehicleId);

public sealed record UpdateDriverLocationRequest(double Latitude, double Longitude);

public sealed record ChangeDriverVehicleRequest(Guid NewVehicleId);

public sealed record UpdateDriverPhoneNumberRequest(string NewPhoneNumber);

public sealed record UpdateDriverComplianceDocumentsRequest(
    DateTimeOffset LicenseExpiryDate,
    DateTimeOffset InsuranceExpiryDate);

public sealed record CashOutEarningsRequest(decimal Amount, string Currency);
