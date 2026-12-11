using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Driver.Command.CashOutEarnings;
using Tawseelah.Domain.Shared;
namespace Tawseelah.Application.Features.Driver.Command.CashOutEarnings;
internal sealed class CashOutEarningsCommandHandler : ICommandHandler<CashOutEarningsCommand>
{
    private readonly IDriverRepository _driverRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public CashOutEarningsCommandHandler(
        IDriverRepository driverRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _driverRepository = driverRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }
    public async Task<Result> Handle(CashOutEarningsCommand request, CancellationToken cancellationToken)
    {
        var driver = await _driverRepository.GetByIdAsync(request.DriverId, cancellationToken);
        if (driver is null)
        {
            return Result.Failure("Driver not found.", ResultErrorType.NotFound);
        }
        var cashOutResult = driver.CashOutEarnings(
            request.Amount,
            request.Currency,
            _timeProvider.GetUtcNow());
        if (cashOutResult.IsFailure)
            return cashOutResult;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}