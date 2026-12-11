using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Driver.Command.CreateDriver;

public sealed record CreateDriverCommand(
    Guid AuthId,
    string FirstName,
    string LastName,
    string PhoneNumber,
    Guid VehicleId) : ICommand;
