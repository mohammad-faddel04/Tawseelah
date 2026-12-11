using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Shared;
using RiderEntity = Tawseelah.Domain.Entities.Rider;

namespace Tawseelah.Application.Features.Rider.Command.RegisterRider;

internal sealed class RegisterRiderCommandHandler : ICommandHandler<RegisterRiderCommand>
{
    private readonly IRiderRepository _riderRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterRiderCommandHandler(
        IRiderRepository riderRepository,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork)
    {
        _riderRepository = riderRepository;
        _timeProvider = timeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        RegisterRiderCommand request,
        CancellationToken cancellationToken)
    {
        var riderResult = RiderEntity.Create(
            request.RiderId,
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber,
            _timeProvider.GetUtcNow());
        if (riderResult.IsFailure)
            return Result.Failure(riderResult.Error);

        await _riderRepository.AddAsync(riderResult.Value, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
