using System;
using Tawseelah.Application.Abstractions;

namespace Tawseelah.Application.Features.Rides.Commands.AcceptRide;
public sealed record AcceptRideCommand(Guid RideId, Guid VehicleId) : ICommand;
