# VehicleController – Test Documentation

This document describes the automated tests implemented for the VehicleController, aligned with the API's business rules.

## 📌 Purpose of the Tests

The tests were created to validate the correct return values of the controller operations.

## 🧰 Technologies Used

xUnit – Test framework

FluentAssertions – More expressive assertions

Moq – Mock creation using dependency injection

ASP.NET Core MVC – Standard controller structure

EF Core – Testing DbUpdateException scenarios

## 🧱 Test Architecture

The tests follow the standard AAA pattern:

Arrange

Construction of necessary objects and configuration of mocks.

Act

Execution of the actual controller method.

Assert

Verification of the returned result, status code, and content.

## 📋 Tested Scenarios

Below are all implemented tests, grouped by functionality.

## 🔹 1. GetById
✔ GetById_ShouldReturnOk_WhenVehicleExists

Validates that:

When the vehicle exists, the controller returns OkObjectResult.

The returned DTO contains the correct chassis information.

Entity-to-DTO conversion works properly.

✔ GetById_ShouldReturnNotFound_WhenVehicleDoesNotExist

Validates that:

The controller returns NotFoundResult when the service returns null.

## 🔹 2. GetByChassis
✔ GetByChassis_ShouldReturnVehicle_WhenFound

Validates that:

GetByChassisAsync is called with the correct parameters.

An OkObjectResult is returned.

The list contains exactly one vehicle.

The ChassisId matches the expected value.

The test uses It.Is<ChassisId> to ensure equality.

✔ GetByChassis_ShouldReturnNull_WhenNotFound

Validates that:

When no items are found, the controller returns null.

## 🔹 3. GetAll
✔ GetAll_ShouldReturnListOfVehicles

Validates that:

The API returns a list of vehicles.

The status code is 200 OK.

DTO conversion is executed correctly.

The number of returned items matches the expected count.

## 🔹 4. Create
✔ Create_ShouldReturnCreatedVehicle

Validates that:

The controller returns CreatedAtAction.

The generated ID is correctly included in the DTO.

The service receives a properly mapped Vehicle entity.

✔ Create_ShouldReturnConflict_WhenChassisAlreadyExists

Simulates a duplicate key exception:

The service throws a DbUpdateException.

The controller returns 409 Conflict.

The message "ChassisId already registered." is included in the response body.

## 🔹 5. UpdateVehicle
✔ UpdateVehicle_ShouldReturnOk_WhenVehicleIsUpdated

Validates that:

The vehicle is successfully located by ID.

After the update, the controller returns an OkObjectResult with the updated DTO.

✔ UpdateVehicle_ShouldReturnBadRequest_WhenIdMismatch

Validates that:

If the ID in the route does not match the ID in the body → 400 BadRequest is returned.

✔ UpdateVehicle_ShouldReturnNotFound_WhenVehicleDoesNotExist

Validates that:

When the ID does not exist, the controller returns 404 NotFound.