namespace Tawseelah.Application.Abstractions;

public sealed class DuplicateRideRatingException(Exception innerException)
    : Exception("This participant has already rated this ride.", innerException);
