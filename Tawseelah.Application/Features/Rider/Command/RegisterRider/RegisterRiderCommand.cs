using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Rider.Command.RegisterRider;

public sealed record RegisterRiderCommand(
    Guid RiderId,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber) : ICommand;
