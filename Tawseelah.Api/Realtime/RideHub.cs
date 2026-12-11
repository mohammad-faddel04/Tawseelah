using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Tawseelah.Application.Abstractions;

namespace Tawseelah.Api.Realtime;

[Authorize]
public sealed class RideHub : Hub<IRideClient>
{
    private readonly IRideRepository _rideRepository;

    public RideHub(IRideRepository rideRepository)
    {
        _rideRepository = rideRepository;
    }

    public static string RideGroup(Guid rideId) => $"ride:{rideId}";
    public static string DriverGroup(Guid driverId) => $"driver:{driverId}";

    public async Task JoinRide(Guid rideId)
    {
        await EnsureRideAccessAsync(rideId);
        await Groups.AddToGroupAsync(Context.ConnectionId, RideGroup(rideId));
    }

    public async Task LeaveRide(Guid rideId)
    {
        await EnsureRideAccessAsync(rideId);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, RideGroup(rideId));
    }

    public Task JoinDriverChannel(Guid driverId)
    {
        EnsureDriverChannelAccess(driverId);
        return Groups.AddToGroupAsync(Context.ConnectionId, DriverGroup(driverId));
    }

    public Task LeaveDriverChannel(Guid driverId)
    {
        EnsureDriverChannelAccess(driverId);
        return Groups.RemoveFromGroupAsync(Context.ConnectionId, DriverGroup(driverId));
    }

    private async Task EnsureRideAccessAsync(Guid rideId)
    {
        var userId = GetUserId();
        var ride = await _rideRepository.GetByIdAsync(rideId, Context.ConnectionAborted);
        if (userId is null ||
            ride is null ||
            (!IsInRole("Admin") &&
             ride.RiderId != userId &&
             ride.DriverId != userId))
        {
            throw new HubException("You are not allowed to access this ride.");
        }
    }

    private void EnsureDriverChannelAccess(Guid driverId)
    {
        if (!IsInRole("Admin") &&
            (!IsInRole("Driver") ||
             GetUserId() != driverId))
        {
            throw new HubException("You are not allowed to access this driver channel.");
        }
    }

    private Guid? GetUserId()
    {
        var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? Context.User?.FindFirstValue("sub");
        return Guid.TryParse(userId, out var parsedUserId) ? parsedUserId : null;
    }

    private bool IsInRole(string role) =>
        Context.User?.IsInRole(role) == true ||
        string.Equals(Context.User?.FindFirstValue("role"), role, StringComparison.Ordinal);
}