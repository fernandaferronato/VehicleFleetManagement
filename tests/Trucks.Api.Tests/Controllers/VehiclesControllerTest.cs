using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Vehicles.Api.Controllers;
using Vehicles.Api.Dtos;
using Vehicles.Api.Interfaces;
using Vehicles.Api.Models;
using Vehicles.Api.Services;
using Xunit;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Vehicles.Api.Tests
{
    public class TrucksControllerTests
    {
        private readonly Mock<IVehicleService> _mockService;
        private readonly VehicleController _controller;


        public TrucksControllerTests()
        {
            // VehicleServiceMock
            _mockService = new Mock<IVehicleService>(); 
            _controller = new VehicleController(_mockService.Object);
        }

        [Fact]
        public async Task GetById_ShouldReturnOk_WhenVehicleExists()
        {
            // Arrange
            ChassisId chassisId = new()
            {
                ChassisSeries = "ABC",
                ChassisNumber = 1
            };

            var truck = new Vehicle { Id = 1, ChassisId = chassisId, Type = VehicleType.Truck, PassengerCount = 1, Color = "Azul" };
            _mockService.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(truck);

            // Act
            var result = await _controller.GetById(1);

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            var dto = okResult!.Value as VehicleDto;
            dto!.ChassisId.ChassisNumber.Should().Be(1u);
            dto!.ChassisId.ChassisSeries.Should().Be("ABC");
        }

        [Fact]
        public async Task GetById_ShouldReturnNotFound_WhenVehicleDoesNotExist()
        {
            _mockService.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((Vehicle?)null);

            var result = await _controller.GetById(99);

            result.Result.Should().BeOfType<NotFoundResult>();
        }
        
        [Fact]
        public async Task GetByChassis_ShouldReturnVehicle_WhenFound()
        {
            // Arrange
            ChassisId chassisId = new()
            {
                ChassisSeries = "ABC",
                ChassisNumber = 1
            };

            var cars = new[]
            {
                new Vehicle { Id = 1, ChassisId = chassisId, Type = VehicleType.Car, PassengerCount = 4, Color = "Branca"} 
            };

            //_mockService.Setup(s => s.GetByChassisAsync(chassisId)).ReturnsAsync(cars);
            _mockService
                .Setup(s => s.GetByChassisAsync(It.Is<ChassisId>(c =>
                c.ChassisSeries == chassisId.ChassisSeries &&
                c.ChassisNumber == chassisId.ChassisNumber)))
                .ReturnsAsync(cars);

            // Act
            var result = await _controller.GetByChassis(chassisId.ChassisNumber, chassisId.ChassisSeries);
            var okResult = result?.Result as OkObjectResult;
            var value = okResult?.Value as IEnumerable<VehicleDto>;

            // Assert
            okResult.Should().NotBeNull();
            value.Should().ContainSingle();
            value.First().ChassisId.Should().Be(chassisId);
        }

        [Fact]
        public async Task GetByChassis_ShouldReturnNull_WhenNotFound()
        {
            // Arrange
            ChassisId chassisId = new()
            {
                ChassisSeries = "NOTFOUND",
                ChassisNumber = 1
            };
            _mockService.Setup(s => s.GetByChassisAsync(chassisId)).ReturnsAsync(System.Array.Empty<Vehicle>());

            // Act
            var result = await _controller.GetByChassis(chassisId.ChassisNumber, chassisId.ChassisSeries);

            // Assert
            result?.Result.Should().BeNull();
        }
        
        [Fact]
        public async Task GetAll_ShouldReturnListOfVehicles()
        {
            // Arrange
            ChassisId chassisId1 = new()
            {
                ChassisSeries = "ABC",
                ChassisNumber = 1
            };

            ChassisId chassisId2 = new()
            {
                ChassisSeries = "DEF",
                ChassisNumber = 1
            };

            var buses = new List<Vehicle>
            {
                new Vehicle { Id = 1, ChassisId = chassisId1, Type = VehicleType.Car, PassengerCount = 4, Color = "Vermelha"},
                new Vehicle { Id = 2, ChassisId = chassisId2, Type = VehicleType.Car, PassengerCount = 4, Color = "Cinza"}
            };

            _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(buses);

            // Act
            var result = await _controller.GetAll();
            var okResult = result.Result as OkObjectResult;
            var value = okResult!.Value as IEnumerable<VehicleDto>;

            // Assert
            okResult.Should().NotBeNull();
            value.Should().HaveCount(2);
            value.First().ChassisId.Should().Be(chassisId1);
        }

        [Fact]
        public async Task Create_ShouldReturnCreatedVehicle()
        {
            // Arrange
            ChassisId chassisId = new()
            {
                ChassisSeries = "ABC",
                ChassisNumber = 1
            };

            var dto = new VehicleCreateDto
            {
                ChassisId = chassisId,
                Type = VehicleType.Truck,
                PassengerCount = 1,
                Color = "Preto"
            };

            var createdTruck = new Vehicle { Id = 10, ChassisId = dto.ChassisId, Type = dto.Type, PassengerCount = dto.PassengerCount, Color = dto.Color};

            _mockService.Setup(s => s.CreateAsync(It.IsAny<Vehicle>()))
                        .ReturnsAsync(createdTruck);

            // Act
            var result = await _controller.Create(dto);

            // Assert
            var createdAt = result.Result as CreatedAtActionResult;
            createdAt.Should().NotBeNull();
            var returnDto = createdAt!.Value as VehicleDto;
            returnDto!.Id.Should().Be(10);
            returnDto.ChassisId.Should().Be(chassisId);
        }

        [Fact]
        public async Task Create_ShouldReturnConflict_WhenChassisAlreadyExists()
        {
            // Arrange
            ChassisId chassisId = new()
            {
                ChassisSeries = "ABC",
                ChassisNumber = 1
            };

            var truck = new VehicleCreateDto
            {
                ChassisId = chassisId,
                Type = VehicleType.Truck,
                PassengerCount = 1,
                Color = "Preto"
            };

            // Simulate key duplication error in the database
            _mockService.Setup(s => s.CreateAsync(It.IsAny<Vehicle>()))
                        .ThrowsAsync(new DbUpdateException("Duplicate key error"));

            // Act
            var result = await _controller.Create(truck);

            // Assert
            var conflict = result.Result as ConflictObjectResult;
            conflict.Should().NotBeNull();
            conflict!.StatusCode.Should().Be(409);
            var value = conflict.Value as ErrorResponse;
            value!.Message.Should().Be("ChassisId já cadastrado.");
            //conflict.Value.Should().Be("ChassisId já cadastrado.");
        }
        
        [Fact]
        public async Task UpdateVehicle_ShouldReturnOk_WhenVehicleIsUpdated()
        {
            // Arrange
            ChassisId chassisId = new()
            {
                ChassisSeries = "ABC",
                ChassisNumber = 1
            };

            var car = new Vehicle { Id = 9, ChassisId = chassisId, Type = VehicleType.Car, PassengerCount = 4, Color = "Branca" };

            _mockService.Setup(s => s.GetByIdAsync(9)).ReturnsAsync(car);
            _mockService.Setup(s => s.UpdateAsync(It.IsAny<Vehicle>())).ReturnsAsync(car);

            // Act
            var result = await _controller.UpdateVehicle(9, car);
            var okResult = result as OkObjectResult;
            var value = okResult?.Value as VehicleDto;

            // Assert
            okResult.Should().NotBeNull();
            value!.Id.Should().Be(9);
            value.Color.Should().Be("Branca");
        }

        [Fact]
        public async Task UpdateVehicle_ShouldReturnBadRequest_WhenIdMismatch()
        {
            // Arrange
            ChassisId chassisId = new()
            {
                ChassisSeries = "ABC",
                ChassisNumber = 1
            };

            var bus = new Vehicle { Id = 2, ChassisId = chassisId, Type = VehicleType.Bus, PassengerCount = 42, Color = "Cinza" };

            // Act
            var result = await _controller.UpdateVehicle(1, bus);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task UpdateVehicle_ShouldReturnNotFound_WhenVehicleDoesNotExist()
        {
            // Arrange
            ChassisId chassisId = new()
            {
                ChassisSeries = "ABC",
                ChassisNumber = 1
            };

            var truck = new Vehicle { Id = 1, ChassisId = chassisId, Type = VehicleType.Truck, PassengerCount = 1, Color = "Preta" };

            _mockService.Setup(s => s.GetByIdAsync(1)).ReturnsAsync((Vehicle?)null);

            // Act
            var result = await _controller.UpdateVehicle(1, truck);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

    }
}
