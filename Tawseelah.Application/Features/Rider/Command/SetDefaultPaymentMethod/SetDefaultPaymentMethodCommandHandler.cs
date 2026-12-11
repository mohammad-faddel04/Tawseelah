using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Rider.Command.SetDefaultPaymentMethod;

internal sealed class SetDefaultPaymentMethodCommandHandler : ICommandHandler<SetDefaultPaymentMethodCommand>
{
    private readonly IRiderRepository _riderRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public SetDefaultPaymentMethodCommandHandler(
        IRiderRepository riderRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _riderRepository = riderRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        SetDefaultPaymentMethodCommand request,
        CancellationToken cancellationToken)
    {
        var rider = await _riderRepository.GetByIdAsync(request.RiderId, cancellationToken);
        if (rider is null)
            return Result.Failure("Rider not found.", ResultErrorType.NotFound);

        var setDefaultResult = rider.SetDefaultPaymentMethod(
            request.PaymentMethodId,
            _timeProvider.GetUtcNow());
        if (setDefaultResult.IsFailure)
            return setDefaultResult;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
