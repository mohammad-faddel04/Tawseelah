using Tawseelah.Application.Abstractions;
namespace Tawseelah.Application.Features.Driver.Command.GoOffline;
public sealed record GoOfflineCommand(Guid DriverId) : ICommand
{
}