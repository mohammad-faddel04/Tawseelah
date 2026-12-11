namespace Tawseelah.Domain.Entities;

public sealed class RideRating
{
    public Guid Id { get; private set; }
    public Guid RideId { get; private set; }
    public Guid RaterId { get; private set; }
    public Guid RatedUserId { get; private set; }
    public int Stars { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private RideRating()
    {
    }

    internal RideRating(Guid rideId, Guid raterId, Guid ratedUserId, int stars, DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        RideId = rideId;
        RaterId = raterId;
        RatedUserId = ratedUserId;
        Stars = stars;
        CreatedAt = createdAt;
    }
}
