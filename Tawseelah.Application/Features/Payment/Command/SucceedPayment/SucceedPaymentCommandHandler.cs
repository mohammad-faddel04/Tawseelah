using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Payment.Command.SucceedPayment;

internal sealed class SucceedPaymentCommandHandler : ICommandHandler<SucceedPaymentCommand>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public SucceedPaymentCommandHandler(
        IPaymentRepository paymentRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _paymentRepository = paymentRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        SucceedPaymentCommand request,
        CancellationToken cancellationToken)
    {
        var payment = await _paymentRepository.GetByRideIdAsync(request.RideId, cancellationToken);
        if (payment is null)
            return Result.Failure("Payment not found for ride.", ResultErrorType.NotFound);

        var result = payment.Succeed(request.ProviderReference, _timeProvider.GetUtcNow());
        if (result.IsFailure)
            return result;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
