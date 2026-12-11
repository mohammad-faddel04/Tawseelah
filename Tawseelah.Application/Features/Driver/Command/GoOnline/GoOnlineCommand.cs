using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Driver.Command.GoOnline;

public sealed record GoOnlineCommand(Guid DriverId) : ICommand;
