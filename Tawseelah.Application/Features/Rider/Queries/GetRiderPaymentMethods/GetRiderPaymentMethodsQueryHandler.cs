using Tawseelah.Application.Abstractions;
using Tawseelah.Application.Features.Rider.Queries.DTOs;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Features.Rider.Queries.GetRiderPaymentMethods;

internal sealed class GetRiderPaymentMethodsQueryHandler
    : IQueryHandler<GetRiderPaymentMethodsQuery, IReadOnlyList<RiderPaymentMethodResponse>>
{
    private readonly IRiderRepository _riderRepository;

    public GetRiderPaymentMethodsQueryHandler(IRiderRepository riderRepository)
    {
        _riderRepository = riderRepository;
    }

    public async Task<Result<IReadOnlyList<RiderPaymentMethodResponse>>> Handle(
        GetRiderPaymentMethodsQuery request,
        CancellationToken cancellationToken)
    {
        var rider = await _riderRepository.GetByIdWithPaymentMethodsAsync(
            request.RiderId,
            cancellationToken);

        if (rider is null)
            return Result.Failure<IReadOnlyList<RiderPaymentMethodResponse>>("Rider not found.");

        IReadOnlyList<RiderPaymentMethodResponse> response = rider.PaymentMethods
            .OrderByDescending(paymentMethod => paymentMethod.IsDefault)
            .ThenBy(paymentMethod => paymentMethod.Id)
            .Select(paymentMethod => new RiderPaymentMethodResponse(
                paymentMethod.Id,
                paymentMethod.Last4Digits,
                paymentMethod.IsDefault))
            .ToArray();

        return Result.Success(response);
    }
}
