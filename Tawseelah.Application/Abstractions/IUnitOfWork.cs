namespace Tawseelah.Application.Abstractions;

public interface IUnitOfWork
{
    // Saves all changes made in this context to the database.
    // Returns the number of state entries written to the database.
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    void ClearTrackedChanges();
}