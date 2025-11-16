using Vehicles.Api.Models;

namespace Vehicles.Api.Interfaces
{
    public interface IVehicleService
    {
        Task<Vehicle?> GetByIdAsync(int id);
        Task<Vehicle[]> GetByChassisAsync(ChassisId chassisId);
        Task<List<Vehicle>> GetAllAsync();
        Task<Vehicle> CreateAsync(Vehicle truck);
        Task<Vehicle?> UpdateAsync(Vehicle truck);
    }
}