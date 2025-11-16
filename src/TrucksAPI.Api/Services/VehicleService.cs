using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vehicles.Api.Data;
using Vehicles.Api.Interfaces;
using Vehicles.Api.Models;

namespace Vehicles.Api.Services;

// Service responsible for managing vehicles entities in the database

public class VehicleService : IVehicleService
{
    private readonly VehicleDbContext _db;

    public VehicleService(VehicleDbContext db) => _db = db;

    // Retrieves all vehicles
    public async Task<List<Vehicle>> GetAllAsync() => await _db.Vehicles.AsNoTracking().ToListAsync();

    // Retrieves a vehicle by its ID (returns null if not found)
    public async Task<Vehicle?> GetByIdAsync(int id) => await _db.Vehicles.FindAsync(id);

    public async Task<ActionResult<IEnumerable<Vehicle>>> GetByChassis([FromQuery] string strChassisId)
    {
        var chassisId = new ChassisId
        {
            ChassisSeries = strChassisId
        };

        var vehicles = await GetByChassisAsync(chassisId);

        if (vehicles != null)
        {
            return vehicles;
        }
        else
        {
            return null;
        }
    }

    // Retrieves vehicles by chassis ID
    public async Task<Vehicle[]> GetByChassisAsync(ChassisId chassis) =>
        await _db.Vehicles
                .AsNoTracking()
                .Where(t =>
                    t.ChassisId.ChassisSeries == chassis.ChassisSeries &&
                    t.ChassisId.ChassisNumber == chassis.ChassisNumber)
                .ToArrayAsync();

    // Creates a new vehicle and saves it to the database
    public async Task<Vehicle> CreateAsync(Vehicle entity)
    {
        _db.Vehicles.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    // Updates an existing vehicle and saves it to the database
    public async Task<Vehicle?> UpdateAsync(Vehicle entity)
    {
        var existing = await _db.Vehicles.FindAsync(entity.Id);
        if (existing == null) return null;
        
        _db.Entry(existing).CurrentValues.SetValues(entity);
        await _db.SaveChangesAsync();
        return existing;
    }
}