using Tawseelah.Application.Abstractions;
namespace Tawseelah.Application.Features.Driver.Command.CashOutEarnings;

public sealed record CashOutEarningsCommand(Guid DriverId, decimal Amount,String Currency) : ICommand
{
}