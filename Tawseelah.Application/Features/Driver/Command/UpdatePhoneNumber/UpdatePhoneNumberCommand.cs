using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Driver.Command.UpdatePhoneNumber;

public sealed record UpdatePhoneNumberCommand(Guid DriverId, string NewPhoneNumber) : ICommand;
