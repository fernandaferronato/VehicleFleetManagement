using System.ComponentModel.DataAnnotations;
using Vehicles.Api.Models;

namespace Vehicles.Api.Dtos;

public class VehicleUpdateDto
{
    [Required]
    public required ChassisId ChassisId { get; set; }

    [Required]
    public VehicleType Type { get; set; }

    [Required]
    public uint PassengerCount { get; set; }

    [Required]
    public string Color { get; set; } = string.Empty;
}