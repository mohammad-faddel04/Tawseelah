using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Entities;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Rider.Command.AddPaymentMethod;

internal sealed class AddPaymentMethodCommandHandler : ICommandHandler<AddPaymentMethodCommand>
{
    private readonly IRiderRepository _riderRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public AddPaymentMethodCommandHandler(
        IRiderRepository riderRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _riderRepository = riderRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        AddPaymentMethodCommand request,
        CancellationToken cancellationToken)
    {
        var rider = await _riderRepository.GetByIdAsync(request.RiderId, cancellationToken);
        if (rider is null)
            return Result.Failure("Rider not found.", ResultErrorType.NotFound);

        var timestamp = _timeProvider.GetUtcNow();
        var paymentMethodResult = PaymentMethod.Create(
            request.Token,
            request.Last4Digits,
            timestamp);
        if (paymentMethodResult.IsFailure)
            return Result.Failure(paymentMethodResult.Error);

        var addPaymentMethodResult = rider.AddPaymentMethod(paymentMethodResult.Value, timestamp);
        if (addPaymentMethodResult.IsFailure)
            return addPaymentMethodResult;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
