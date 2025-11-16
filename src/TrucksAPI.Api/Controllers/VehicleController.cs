using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vehicles.Api.Dtos;
using Vehicles.Api.Interfaces;
using Vehicles.Api.Models;

namespace Vehicles.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehicleController : ControllerBase
{
    private readonly IVehicleService _service;

    public VehicleController(IVehicleService service)
    {
        _service = service;
    }

    // Returns all vehicles
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VehicleDto>>> GetAll()
    {
        var items = await _service.GetAllAsync();
        return Ok(items.Select(ToDto));
    }

    // Returns a vehicle by its id
    [HttpGet("byId/{id:int}")]
    public async Task<ActionResult<VehicleDto>> GetById(int id)
    {
        var vehicle = await _service.GetByIdAsync(id);
        
        if (vehicle == null) return NotFound();
        return Ok(ToDto(vehicle));
    }

    // Returns vehicle that match a given chassisId
    [HttpGet("by-chassis")]
    public async Task<ActionResult<VehicleDto>> GetByChassis(
        [FromQuery] uint chassisNumber,
        [FromQuery] string chassisSeries)
    {
        var chassisId = new ChassisId()
        {
            ChassisSeries = chassisSeries,
            ChassisNumber = chassisNumber
        };

        var items = await _service.GetByChassisAsync(chassisId);

        if (items == null || items.Length == 0) return null; // NotFound();
        var dtos = items.Select(t => ToDto(t));

    return Ok(dtos);
    }

    // Creates a new vehicle
    [HttpPost]
    public async Task<ActionResult<VehicleDto>> Create([FromBody] VehicleCreateDto dto)
    {
        var entity = new Vehicle
        {
            ChassisId = dto.ChassisId,
            Type = dto.Type,
            PassengerCount = PassengerRules.GetPassengers(dto.Type),
            Color = dto.Color
        };

        try
        {
            var created = await _service.CreateAsync(entity);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, ToDto(created));
        }
        catch (DbUpdateException)
        {
            //return Conflict(new { message = "ChassisId já cadastrado." });
            return Conflict(new ErrorResponse { Message = "ChassisId já cadastrado." });
        }
    }

    // Updates an existing vehicle
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateVehicle(int id, Vehicle updatedVehicle)
    {
        if (id != updatedVehicle.Id)
            return BadRequest("ID do veículo não corresponde ao parâmetro da URL.");

        var existing = await _service.GetByIdAsync(id);
        if (existing == null)
        return NotFound();
        
        existing.Color = updatedVehicle.Color;
        
        await _service.UpdateAsync(existing);
        return Ok(ToDto(existing));
    }

    // Helper method to convert Entity -> DTO
    private static VehicleDto ToDto(Vehicle t) => new(
        t.Id, t.ChassisId, t.Type, t.PassengerCount, t.Color);
}

public class ErrorResponse
{
    public string Message { get; set; } = string.Empty;
}