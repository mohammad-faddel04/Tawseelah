namespace Tawseelah.Application.Abstractions;

public sealed class OptimisticConcurrencyException(Exception innerException)
    : Exception("The data changed while the operation was being saved.", innerException);
