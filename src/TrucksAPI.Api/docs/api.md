# Vehicle API – Controller Documentation

This document describes the endpoints exposed by the VehicleController.
It includes request formats, response structures, error handling, and examples.

## 📌 Overview

The Vehicle API provides endpoints to:

Retrieve all vehicles

Retrieve a vehicle by ID

Retrieve vehicles by chassis information

Create a new vehicle

Update an existing vehicle

Base route:

/api/vehicle

## 📚 Endpoints
### 🔹 GET /api/vehicle
Get all vehicles

Returns a list of all registered vehicles.

Response - 200 OK

```bash
[
  {
    "id": 1,
    "chassisId": { "chassisSeries": "ABC", "chassisNumber": 123 },
    "type": "Car",
    "passengerCount": 4,
    "color": "White"
  }
]
```

### 🔹 GET /api/vehicle/byId/{id}
Get vehicle by ID

Responses

✔ 200 OK

Returns the vehicle DTO.

❌ 404 Not Found

Vehicle not found.

### 🔹 GET /api/vehicle/by-chassis
Get vehicles by chassis information

Example request:
GET /api/vehicle/by-chassis?chassisNumber=1&chassisSeries=ABC

Responses

✔ 200 OK

Returns a list of vehicles matching the chassis.

If no vehicles are found, the method returns null.

### 🔹 POST /api/vehicle
Create a new vehicle
Request body

```bash
{
  "chassisId": { "chassisSeries": "ABC", "chassisNumber": 1 },
  "type": "Car",
  "color": "White"
}
```

The API automatically calculates PassengerCount based on vehicle type.

Responses

✔ 201 Created

Returns the created vehicle and location header.

❌ 409 Conflict

When a vehicle with the same chassis already exists.

### 🔹 PUT /api/vehicle/{id}
Update an existing vehicle

Only the vehicle color can be updated.

```bash
Request body
{
  "id": 1,
  "color": "Red"
}
```

Responses

✔ 200 OK

Vehicle updated successfully.

❌ 400 Bad Request

ID in the URL does not match ID in the body.

❌ 404 Not Found

Vehicle with the given ID does not exist.

### 🧱 DTO Structure
VehicleDto

```bash
public record VehicleDto(
    int Id,
    ChassisId ChassisId,
    VehicleType Type,
    int PassengerCount,
    string Color
);
```

### 🔧 Internal Mapping

The API uses a private helper:

```bash
private static VehicleDto ToDto(Vehicle t)
```

to convert Vehicle entities into VehicleDto.