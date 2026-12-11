using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Driver.Command.SuspendDriver;

public sealed record SuspendDriverCommand(Guid DriverId) : ICommand;
