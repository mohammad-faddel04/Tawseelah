using Tawseelah.Domain.Entities;

namespace Tawseelah.Application.Abstractions;

public interface IRiderRepository
{
    Task<Rider?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Rider?> GetByIdWithPaymentMethodsAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Rider rider, CancellationToken cancellationToken = default);
}
