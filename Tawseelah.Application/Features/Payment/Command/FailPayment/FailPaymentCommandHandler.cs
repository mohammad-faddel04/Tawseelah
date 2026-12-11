using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Payment.Command.FailPayment;

internal sealed class FailPaymentCommandHandler : ICommandHandler<FailPaymentCommand>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public FailPaymentCommandHandler(
        IPaymentRepository paymentRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _paymentRepository = paymentRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        FailPaymentCommand request,
        CancellationToken cancellationToken)
    {
        var payment = await _paymentRepository.GetByRideIdAsync(request.RideId, cancellationToken);
        if (payment is null)
            return Result.Failure("Payment not found for ride.", ResultErrorType.NotFound);

        var result = payment.Fail(_timeProvider.GetUtcNow());
        if (result.IsFailure)
            return result;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
