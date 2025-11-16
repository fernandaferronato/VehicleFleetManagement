using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Vehicles.Api.Models;

public class Vehicle
{
    public int Id { get; set; }

    [Required]
    public required ChassisId ChassisId { get; set; }
    
    [Required]
    public VehicleType Type { get; set; } // "Truck", "Bus", "Car"

    [Required]
    public uint PassengerCount { get; set; }

    [Required]
    public string Color { get; set; } = string.Empty;
}

[Owned]
public class ChassisId
{
    public string ChassisSeries { get; set; } = string.Empty;
    public uint ChassisNumber { get; set; }
}

public static class PassengerRules
{
    public static uint GetPassengers(VehicleType type) =>
        type switch
        {
            VehicleType.Truck => 1,
            VehicleType.Bus => 42,
            VehicleType.Car => 4
        };
}