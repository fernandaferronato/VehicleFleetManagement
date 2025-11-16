using Vehicles.Api.Models;

namespace Vehicles.Api.Dtos;

public record VehicleDto(
    int Id,
    ChassisId ChassisId,
    VehicleType Type,
    uint PassengerCount,
    string Color
);