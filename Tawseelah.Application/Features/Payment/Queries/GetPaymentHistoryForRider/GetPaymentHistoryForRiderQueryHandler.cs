using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Payment.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Payment.Queries.GetPaymentHistoryForRider;

internal sealed class GetPaymentHistoryForRiderQueryHandler
    : IQueryHandler<GetPaymentHistoryForRiderQuery, IReadOnlyList<PaymentResponse>>
{
    private readonly IPaymentRepository _paymentRepository;

    public GetPaymentHistoryForRiderQueryHandler(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<Result<IReadOnlyList<PaymentResponse>>> Handle(
        GetPaymentHistoryForRiderQuery request,
        CancellationToken cancellationToken)
    {
        var payments = await _paymentRepository.GetHistoryByRiderIdAsync(
            request.RiderId,
            cancellationToken);
        IReadOnlyList<PaymentResponse> response = payments
            .Select(PaymentResponseMapper.Map)
            .ToArray();

        return Result.Success(response);
    }
}
