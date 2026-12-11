using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.SupportTicket.Command.CloseSupportTicket;
using Tawseelah.Application.Features.SupportTicket.Command.CreateSupportTicket;
using Tawseelah.Application.Features.SupportTicket.Command.EscalateSupportTicket;
using Tawseelah.Application.Features.SupportTicket.Command.ResolveSupportTicket;
using Tawseelah.Application.Features.SupportTicket.Command.StartSupportTicketProgress;
using Tawseelah.Application.Features.SupportTicket.Queries.GetSupportTicketById;
using Tawseelah.Application.Features.SupportTicket.Queries.GetSupportTicketsByRide;
using Tawseelah.Domain.Enums;

namespace Tawseelah.Api.Controllers;

[Route("api/support-tickets")]
[Authorize]
public sealed class SupportTicketsController(
    ISender sender,
    ICurrentUserService currentUserService) : ApiController(sender, currentUserService)
{
    [HttpPost]
    [Authorize(Roles = "Rider,Driver,Admin")]
    public async Task<IActionResult> Create(
        [FromBody] CreateSupportTicketRequest request,
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new CreateSupportTicketCommand(
                request.RideId,
                request.IssueText,
                request.Priority),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value },
            new { id = result.Value });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new GetSupportTicketByIdQuery(id),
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
        var result = await Sender.Send(
            new GetSupportTicketsByRideQuery(rideId),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok(result.Value);
    }

    [HttpPost("{id:guid}/progress")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> StartProgress(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new StartSupportTicketProgressCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok();
    }

    [HttpPost("{id:guid}/resolve")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Resolve(
        Guid id,
        [FromBody] ResolveSupportTicketRequest request,
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new ResolveSupportTicketCommand(id, request.Response),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok();
    }

    [HttpPost("{id:guid}/escalate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Escalate(
        Guid id,
        [FromBody] EscalateSupportTicketRequest request,
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new EscalateSupportTicketCommand(id, request.NewPriority),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok();
    }

    [HttpPost("{id:guid}/close")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Close(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await Sender.Send(
            new CloseSupportTicketCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return HandleFailure(result);

        return Ok();
    }

}

public sealed record CreateSupportTicketRequest(
    Guid RideId,
    string IssueText,
    TicketPriority Priority = TicketPriority.Medium);

public sealed record ResolveSupportTicketRequest(string Response);

public sealed record EscalateSupportTicketRequest(TicketPriority NewPriority);
