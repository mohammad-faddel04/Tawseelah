using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tawseelah.Application.Abstractions;
namespace Tawseelah.Infrastructure.Persistence;
internal sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _dbContext;
    public UnitOfWork(ApplicationDbContext dbContext)
    {
        _dbContext=dbContext;
    }
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken=default)
    {
        try
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new OptimisticConcurrencyException(exception);
        }
        catch (DbUpdateException exception) when (IsUniquePaymentIdempotencyKey(exception))
        {
            throw new DuplicatePaymentIdempotencyKeyException(exception);
        }
        catch (DbUpdateException exception) when (IsUniquePaymentRideId(exception))
        {
            throw new PaymentRideConflictException(exception);
        }
        catch (DbUpdateException exception) when (IsDuplicateRideRating(exception))
        {
            throw new DuplicateRideRatingException(exception);
        }
    }

    public void ClearTrackedChanges()
    {
        _dbContext.ChangeTracker.Clear();
    }

    private static bool IsDuplicateRideRating(DbUpdateException exception)
    {
        return IsUniqueViolation(exception, "IX_RideRating_RideId_RaterId");
    }

    private static bool IsUniquePaymentIdempotencyKey(DbUpdateException exception)
    {
        return IsUniqueViolation(exception, "IX_Payments_IdempotencyKey");
    }

    private static bool IsUniquePaymentRideId(DbUpdateException exception)
    {
        return IsUniqueViolation(exception, "IX_Payments_RideId");
    }

    private static bool IsUniqueViolation(DbUpdateException exception, string constraintName)
    {
        for (var innerException = exception.InnerException;
             innerException is not null;
             innerException = innerException.InnerException)
        {
            if (innerException is PostgresException postgresException &&
                postgresException.SqlState == PostgresErrorCodes.UniqueViolation &&
                postgresException.ConstraintName == constraintName)
            {
                return true;
            }
        }

        return false;
    }
}