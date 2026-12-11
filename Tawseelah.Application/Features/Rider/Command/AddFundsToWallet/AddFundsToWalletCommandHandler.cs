using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Application.Features.Rider.Command.AddFundsToWallet;

internal sealed class AddFundsToWalletCommandHandler : ICommandHandler<AddFundsToWalletCommand>
{
    private readonly IRiderRepository _riderRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public AddFundsToWalletCommandHandler(
        IRiderRepository riderRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _riderRepository = riderRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        AddFundsToWalletCommand request,
        CancellationToken cancellationToken)
    {
        var rider = await _riderRepository.GetByIdAsync(request.RiderId, cancellationToken);
        if (rider is null)
            return Result.Failure("Rider not found.", ResultErrorType.NotFound);

        var amountResult = Money.Create(request.Amount);
        if (amountResult.IsFailure)
            return Result.Failure(amountResult.Error);

        var addFundsResult = rider.AddFunds(amountResult.Value, _timeProvider.GetUtcNow());
        if (addFundsResult.IsFailure)
            return addFundsResult;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
