using Microsoft.EntityFrameworkCore;
using Vehicles.Api.Models;

namespace Vehicles.Api.Data;

public class VehicleDbContext : DbContext
{
    public VehicleDbContext(DbContextOptions<VehicleDbContext> options) : base(options) {}

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.OwnsOne(v => v.ChassisId, owned =>
            {
                owned.Property(c => c.ChassisSeries)
                 .HasColumnName("ChassisSeries")
                 .IsRequired();

                owned.Property(c => c.ChassisNumber)
                     .HasColumnName("ChassisNumber")
                     .IsRequired();

                owned.HasIndex("ChassisSeries", "ChassisNumber")
                .IsUnique();
            });

            
        });
    }
}