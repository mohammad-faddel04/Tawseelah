using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Rides.Commands.MarkRiderNoShow;

public sealed record MarkRiderNoShowCommand(Guid RideId)
    : ICommand<NoShowFeeResponse>;
