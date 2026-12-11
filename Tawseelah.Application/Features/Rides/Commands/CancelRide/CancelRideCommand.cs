using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Enums;

namespace Tawseelah.Application.Features.Rides.Commands.CancelRide;

public sealed record CancelRideCommand(Guid RideId, CancellationReason Reason) : ICommand;
