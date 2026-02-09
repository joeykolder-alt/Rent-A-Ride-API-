namespace RentARide.Application.DTOs.Vehicle;

public record VehicleDto(
    Guid Id,
    string Model,
    int Year,
    string LicensePlate,
    decimal DailyPrice,
    string Status,
    VehicleTypeDto VehicleType);
